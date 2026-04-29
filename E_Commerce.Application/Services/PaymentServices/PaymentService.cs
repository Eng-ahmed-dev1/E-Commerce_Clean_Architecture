namespace E_Commerce.Application
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PaymentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // CRUD Operations
        public async Task<Result<IEnumerable<PaymentReadViewModel>>> GetAllAsync()
        {
            var payments = await _unitOfWork.GetRepo<Payment>().GetAllAsync();
            var result = _mapper.Map<IEnumerable<PaymentReadViewModel>>(payments);
            return Result<IEnumerable<PaymentReadViewModel>>.Success(result);
        }

        public async Task<Result<PaymentReadViewModel>> GetByIdAsync(int id)
        {
            var payment = await _unitOfWork.GetRepo<Payment>().GetByIdAsync(id);
            if (payment is null)
                return Result<PaymentReadViewModel>.Failure("PAYMENT_NOT_FOUND", "Payment not found");

            var result = _mapper.Map<PaymentReadViewModel>(payment);
            return Result<PaymentReadViewModel>.Success(result);
        }

        public async Task<Result<int>> CreateAsync(PaymentCreateViewModel model)
        {
            var payment = _mapper.Map<Payment>(model);
            payment.PaymentDate = DateTime.UtcNow;
            payment.PaymentStatus = PaymentStatusType.Pending;

            await _unitOfWork.GetRepo<Payment>().AddAsync(payment);
            await _unitOfWork.CommitAsync();
            return Result<int>.Success(payment.PaymentId);
        }

        public async Task<Result<bool>> UpdateAsync(PaymentUpdateViewModel model)
        {
            var payment = await _unitOfWork.GetRepo<Payment>().GetByIdAsync(model.PaymentId);
            if (payment is null)
                return Result<bool>.Failure("PAYMENT_NOT_FOUND", "Payment not found");

            _mapper.Map(model, payment);
            _unitOfWork.GetRepo<Payment>().Update(payment);
            await _unitOfWork.CommitAsync();
            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            var payment = await _unitOfWork.GetRepo<Payment>().GetByIdAsync(id);
            if (payment is null)
                return Result<bool>.Failure("PAYMENT_NOT_FOUND", "Payment not found");

            _unitOfWork.GetRepo<Payment>().Delete(payment);
            await _unitOfWork.CommitAsync();
            return Result<bool>.Success(true);
        }

        // Payment Processing (Simulated)
        public async Task<Result<PaymentReadViewModel>> ProcessPaymentAsync(PaymentCreateViewModel model)
        {
            var payment = _mapper.Map<Payment>(model);
            payment.PaymentDate = DateTime.UtcNow;
            payment.PaymentStatus = PaymentStatusType.Pending;

            // Simulate payment processing
            await _unitOfWork.GetRepo<Payment>().AddAsync(payment);
            await _unitOfWork.CommitAsync();

            // Simulate successful payment
            payment.PaymentStatus = PaymentStatusType.Completed;
            payment.TransactionReference = Guid.NewGuid().ToString();
            _unitOfWork.GetRepo<Payment>().Update(payment);
            await _unitOfWork.CommitAsync();

            var result = _mapper.Map<PaymentReadViewModel>(payment);
            return Result<PaymentReadViewModel>.Success(result);
        }

        public async Task<Result<bool>> CancelPaymentAsync(int paymentId)
        {
            var payment = await _unitOfWork.GetRepo<Payment>().GetByIdAsync(paymentId);
            if (payment is null)
                return Result<bool>.Failure("PAYMENT_NOT_FOUND", "Payment not found");

            if (payment.PaymentStatus == PaymentStatusType.Completed)
                return Result<bool>.Failure("CANNOT_CANCEL", "Cannot cancel completed payment");

            payment.PaymentStatus = PaymentStatusType.Cancelled;
            _unitOfWork.GetRepo<Payment>().Update(payment);
            await _unitOfWork.CommitAsync();

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> RefundPaymentAsync(int paymentId, decimal? amount = null)
        {
            var payment = await _unitOfWork.GetRepo<Payment>().GetByIdAsync(paymentId);
            if (payment is null)
                return Result<bool>.Failure("PAYMENT_NOT_FOUND", "Payment not found");

            if (payment.PaymentStatus != PaymentStatusType.Completed)
                return Result<bool>.Failure("INVALID_STATUS", "Only completed payments can be refunded");

            payment.PaymentStatus = PaymentStatusType.Refunded;
            payment.RefundAmount = amount ?? payment.Amount;
            payment.RefundDate = DateTime.UtcNow;

            _unitOfWork.GetRepo<Payment>().Update(payment);
            await _unitOfWork.CommitAsync();

            return Result<bool>.Success(true);
        }

        // Payment Status Management
        public async Task<Result<bool>> UpdatePaymentStatusAsync(int paymentId, PaymentStatusType status)
        {
            var payment = await _unitOfWork.GetRepo<Payment>().GetByIdAsync(paymentId);
            if (payment is null)
                return Result<bool>.Failure("PAYMENT_NOT_FOUND", "Payment not found");

            payment.PaymentStatus = status;
            _unitOfWork.GetRepo<Payment>().Update(payment);
            await _unitOfWork.CommitAsync();

            return Result<bool>.Success(true);
        }

        public async Task<Result<PaymentStatusType>> GetPaymentStatusAsync(int paymentId)
        {
            var payment = await _unitOfWork.GetRepo<Payment>().GetByIdAsync(paymentId);
            if (payment is null)
                return Result<PaymentStatusType>.Failure("PAYMENT_NOT_FOUND", "Payment not found");

            return Result<PaymentStatusType>.Success(payment.PaymentStatus);
        }

        public async Task<Result<bool>> MarkAsCompletedAsync(int paymentId, string transactionReference)
        {
            var payment = await _unitOfWork.GetRepo<Payment>().GetByIdAsync(paymentId);
            if (payment is null)
                return Result<bool>.Failure("PAYMENT_NOT_FOUND", "Payment not found");

            payment.PaymentStatus = PaymentStatusType.Completed;
            payment.TransactionReference = transactionReference;
            _unitOfWork.GetRepo<Payment>().Update(payment);
            await _unitOfWork.CommitAsync();

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> MarkAsFailedAsync(int paymentId, string failureReason)
        {
            var payment = await _unitOfWork.GetRepo<Payment>().GetByIdAsync(paymentId);
            if (payment is null)
                return Result<bool>.Failure("PAYMENT_NOT_FOUND", "Payment not found");

            payment.PaymentStatus = PaymentStatusType.Failed;
            payment.FailureReason = failureReason;
            _unitOfWork.GetRepo<Payment>().Update(payment);
            await _unitOfWork.CommitAsync();

            return Result<bool>.Success(true);
        }

        // Query Methods
        public async Task<Result<IEnumerable<PaymentReadViewModel>>> GetPaymentsByOrderIdAsync(int orderId)
        {
            var payments = await _unitOfWork.GetRepo<Payment>().FindAsync(p => p.OrderId == orderId);
            var result = _mapper.Map<IEnumerable<PaymentReadViewModel>>(payments);
            return Result<IEnumerable<PaymentReadViewModel>>.Success(result);
        }

        public async Task<Result<IEnumerable<PaymentReadViewModel>>> GetPaymentsByUserIdAsync(int userId)
        {
            var payments = await _unitOfWork.GetRepo<Payment>().FindAsync(p => p.Order.UserId == userId);
            var result = _mapper.Map<IEnumerable<PaymentReadViewModel>>(payments);
            return Result<IEnumerable<PaymentReadViewModel>>.Success(result);
        }

        public async Task<Result<IEnumerable<PaymentReadViewModel>>> GetPaymentsByStatusAsync(PaymentStatusType status)
        {
            var payments = await _unitOfWork.GetRepo<Payment>().FindAsync(p => p.PaymentStatus == status);
            var result = _mapper.Map<IEnumerable<PaymentReadViewModel>>(payments);
            return Result<IEnumerable<PaymentReadViewModel>>.Success(result);
        }

        public async Task<Result<IEnumerable<PaymentReadViewModel>>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var payments = await _unitOfWork.GetRepo<Payment>()
                .FindAsync(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate);
            var result = _mapper.Map<IEnumerable<PaymentReadViewModel>>(payments);
            return Result<IEnumerable<PaymentReadViewModel>>.Success(result);
        }

        // Analytics & Reporting
        public async Task<Result<decimal>> GetTotalPaymentsByUserIdAsync(int userId)
        {
            var payments = await _unitOfWork.GetRepo<Payment>()
                .FindAsync(p => p.Order.UserId == userId && p.PaymentStatus == PaymentStatusType.Completed);
            var total = payments.Sum(p => p.Amount);
            return Result<decimal>.Success(total);
        }

        public async Task<Result<decimal>> GetTotalPaymentsByOrderIdAsync(int orderId)
        {
            var payments = await _unitOfWork.GetRepo<Payment>()
                .FindAsync(p => p.OrderId == orderId && p.PaymentStatus == PaymentStatusType.Completed);
            var total = payments.Sum(p => p.Amount);
            return Result<decimal>.Success(total);
        }

        public async Task<Result<decimal>> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var payments = await _unitOfWork.GetRepo<Payment>().GetAllAsync();

            var filteredPayments = payments.Where(p => p.PaymentStatus == PaymentStatusType.Completed);

            if (startDate.HasValue)
                filteredPayments = filteredPayments.Where(p => p.PaymentDate >= startDate.Value);

            if (endDate.HasValue)
                filteredPayments = filteredPayments.Where(p => p.PaymentDate <= endDate.Value);

            var total = filteredPayments.Sum(p => p.Amount);
            return Result<decimal>.Success(total);
        }

        public async Task<Result<int>> GetPaymentCountByStatusAsync(PaymentStatusType status)
        {
            var payments = await _unitOfWork.GetRepo<Payment>().FindAsync(p => p.PaymentStatus == status);
            var count = payments.Count();
            return Result<int>.Success(count);
        }

        // Payment Gateway Integration (Real - Not Implemented Yet)
        public Task<Result<string>> InitiatePaymentGatewayAsync(int orderId, PaymentStatusType paymentMethod)
        {
            // TODO: Real payment gateway integration (Paymob, Stripe, Fawry, etc.)
            throw new NotImplementedException();
        }

        public Task<Result<bool>> VerifyPaymentAsync(int paymentId, string transactionReference)
        {
            // TODO: Real payment verification with gateway
            throw new NotImplementedException();
        }

        public Task<Result<bool>> HandlePaymentCallbackAsync(string transactionReference, Dictionary<string, string> callbackData)
        {
            // TODO: Real webhook/callback handling from payment gateway
            throw new NotImplementedException();
        }
    }
}