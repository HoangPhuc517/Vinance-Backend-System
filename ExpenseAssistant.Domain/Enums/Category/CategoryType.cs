using ExpenseAssistant.Domain.Enums.Category.Functions;

namespace ExpenseAssistant.Domain.Enums.Category
{
    public enum CategoryType
    {
        /// <summary>
        /// Tiền vào (Income)
        /// </summary>
        [FlowDirection(FlowDirection.Income)]
        Income,

        /// <summary>
        /// Tiền ra (Expense)
        /// </summary>
        [FlowDirection(FlowDirection.Expense)]
        Expense,


        //---------------------------------------


        /// <summary>
        /// Cho vay (Expense)
        /// </summary>
        [FlowDirection(FlowDirection.Expense)]
        Lend,

        /// <summary>
        /// Trả nợ (Expense)
        /// </summary>
        [FlowDirection(FlowDirection.Expense)]
        Repay,

        /// <summary>
        /// Thu nợ (Income)
        /// </summary>
        [FlowDirection(FlowDirection.Income)]
        DebtCollection,

        /// <summary>
        /// Mượn nợ (Income)
        /// </summary>
        [FlowDirection(FlowDirection.Income)]
        Borrow,

        //---------------------------------------

        /// <summary>
        /// Nhân tiền từ webhook
        /// </summary>
        [FlowDirection(FlowDirection.Nore)]
        ReceiveBank,

        /// <summary>
        /// Chuyền tiền từ webhook
        /// </summary>
        [FlowDirection(FlowDirection.Nore)]
        TransferBank,

        /// <summary>
        /// Chuyền tiền giữa các tài khoản ngân hàng, chuyển
        /// </summary>
        [FlowDirection(FlowDirection.Nore)]
        InternalTransferOut,

        /// <summary>
        /// Chuyền tiền giữa các tài khoản ngân hàn, nhận
        /// </summary>
        [FlowDirection(FlowDirection.Nore)]
        InternalTransferIn,

        /// <summary>
        /// Nhận tiền từ webhook Saving
        /// </summary>
        [FlowDirection(FlowDirection.Nore)]
        ReceiveSaving,

        /// <summary>
        /// Chuyển tiền từ webhook Saving
        /// </summary>
        [FlowDirection(FlowDirection.Nore)]
        TransferSaving
    }
}
