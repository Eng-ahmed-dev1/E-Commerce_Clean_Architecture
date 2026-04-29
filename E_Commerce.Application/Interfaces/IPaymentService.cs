
namespace E_Commerce.Application
{
    public interface IPaymentService
    {
        // CRUD Operations
        Task<Result<IEnumerable<PaymentReadViewModel>>> GetAllAsync();
        Task<Result<PaymentReadViewModel>> GetByIdAsync(int id);
        Task<Result<int>> CreateAsync(PaymentCreateViewModel model);
        Task<Result<bool>> UpdateAsync(PaymentUpdateViewModel model);
        Task<Result<bool>> DeleteAsync(int id);

        // Payment Processing
        Task<Result<PaymentReadViewModel>> ProcessPaymentAsync(PaymentCreateViewModel model);
        Task<Result<bool>> VerifyPaymentAsync(int paymentId, string transactionReference);
        Task<Result<bool>> RefundPaymentAsync(int paymentId, decimal? amount = null); // null = full refund
        Task<Result<bool>> CancelPaymentAsync(int paymentId);

        // Payment Status Management
        Task<Result<bool>> UpdatePaymentStatusAsync(int paymentId, PaymentStatusType status);
        Task<Result<PaymentStatusType>> GetPaymentStatusAsync(int paymentId);
        Task<Result<bool>> MarkAsCompletedAsync(int paymentId, string transactionReference);
        Task<Result<bool>> MarkAsFailedAsync(int paymentId, string failureReason);

        // Query Methods
        Task<Result<IEnumerable<PaymentReadViewModel>>> GetPaymentsByOrderIdAsync(int orderId);
        Task<Result<IEnumerable<PaymentReadViewModel>>> GetPaymentsByUserIdAsync(int userId);
        Task<Result<IEnumerable<PaymentReadViewModel>>> GetPaymentsByStatusAsync(PaymentStatusType status);
        Task<Result<IEnumerable<PaymentReadViewModel>>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate);

        // Analytics & Reporting
        Task<Result<decimal>> GetTotalPaymentsByUserIdAsync(int userId);
        Task<Result<decimal>> GetTotalPaymentsByOrderIdAsync(int orderId);
        Task<Result<decimal>> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<Result<int>> GetPaymentCountByStatusAsync(PaymentStatusType status);

        // Payment Gateway Integration (future)
        Task<Result<string>> InitiatePaymentGatewayAsync(int orderId, PaymentStatusType paymentMethod);
        Task<Result<bool>> HandlePaymentCallbackAsync(string transactionReference, Dictionary<string, string> callbackData);
    }
}