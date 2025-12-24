using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ExpenseAssistant.Domain.Stores
{
	public static class ErrorMessages
	{
		#region Login Error
		public const string ErrorMessageIncorrectEmail = "Email đã nhập không đúng.";
		public const string ErrorMessageIncorrectPassword = "Mật khẩu đã nhập không đúng.";
		public const string ErrorMessageUserDeleted = "Tài khoản đã bị xóa.";
		public const string ErrorMessageUserIsUnactive = "Tài khoản đã bị ban.";
		public const string ErrorMessageInvalidRefreshToken = "Refresh token không hợp lệ.";
		public const string ErrorMessageExpiredRefreshToken = "Refresh token đã hết hạn.";
		#endregion
		public const string ErrorMessageUnauthorized = "Bạn chưa đăng nhập.";
		#region Create Object Error
		public const string ErrorMessageServiceTypeExisted = "This service type is existed.";
		#endregion
		public const string ErrorMessageNoPermission = "Bạn không có quyền truy cập vào tài nguyên này.";
		public const string ErrorMessageForbidden = "Bạn không được phép chỉnh sửa dữ liệu này.";
		public const string ErrorMessageInvalidEmail = "Email của bạn chưa được xác minh.";
		public const string ErrorMessageEmailTaken = "Email này đã được sử dụng.";
		public const string ErrorMessageInvalidFileType = "Loại tệp không hợp lệ.";
		public const string ErrorMessagePhoneTaken = "Số điện thoại này đã được sử dụng.";
		public const string ErrorMessageFileTooLarge = "Kích thước tệp vượt quá giới hạn cho phép.";
		public const string ErrorMessageInvalidEndDate = "Thời gian kết thúc không hợp lệ.";
        public const string ErrorMessageConflictBudgetInfor = "Loại ngân sách cho khoảng thời gian này đã được tạo trước đó.";
        public const string ErrorMessageBudgetNotFound = "Bạn chưa có ngân sách nào.";

        public const string ErrorMessageEmailConfirmationError = "Lỗi xảy ra khi xác thực email của bạn.";

		public const string USER_NOT_FOUND = "Không tìm thấy người dùng.";
		public const string EMAIL_ALREADY_EXISTS = "Email này đã được sử dụng.";
		public const string USER_CREATION_FAILED = "Không thể tạo tài khoản người dùng.";
		public const string EMAIL_ALREADY_CONFIRMED = "Email đã được xác thực.";
		public const string EMAIL_CONFIRMATION_FAILED = "Không thể xác thực email.";
		public const string EMAIL_SEND_FAILED = "Không thể gửi email.";
		public const string INTERNAL_SERVER_ERROR = "Lỗi hệ thống.";
		public const string SEND_OTP_ERROR = "Thất bại trong quá trình gửi mã OTP.";

		public const string ErrorMessageLastNameRequired = "Họ và tên là bắt buộc.";
		public const string ErrorMessageInvalidNameLength = "Độ dài họ tên phải từ 2 đến 50 ký tự.";

		public const string ErrorMessageEmailRequired = "Email là bắt buộc.";
		public const string ErrorMessageTokenRequired = "Token là bắt buộc.";
		public const string ErrorMessageOTPRequired = "Mã OTP là bắt buộc.";
		public const string ErrorMessageInvalidEmailFormat = "Định dạng email không hợp lệ.";
		public const string ErrorMessageOTPLengthFormat = "Mã OTP phải chính xác 6 kí tự.";
		public const string ErrorMessageOTPDigitFormat = "Mã OTP phải chính xác 6 chữ số.";
		public const string ErrorMessageInvalidOTP = "Mã OTP không hợp lệ.";

		public const string ErrorMessagePhoneRequired = "Số điện thoại là bắt buộc.";
		public const string ErrorMessageInvalidPhoneFormat = "Số điện thoại không hợp lệ. Phải bắt đầu bằng 0 và có 10 chữ số.";

		public const string ErrorMessagePasswordRequired = "Mật khẩu là bắt buộc.";
		public const string ErrorMessageWeakPassword = "Mật khẩu phải có ít nhất 8 ký tự, gồm 1 chữ in hoa và 1 ký tự đặc biệt.";

		public const string ErrorMessageInvalidFormat = "Định dạng không hợp lệ.";
		public const string ErrorMessageFieldRequired = "Trường này là bắt buộc.";
		public const string ErrorMessageMinLength = "Độ dài quá ngắn.";
		public const string ErrorMessageMaxLength = "Độ dài quá dài.";
        #region Event Error
        public const string ErrorMessageEventUpdateTime = "Có giao dịch nằm ngoài khoảng thời gian mới của sự kiện. Bạn phải xóa giao dịch đó trước khi cập nhập thời gian này.";
        public const string ErrorMessageDeleteEvent = "Sự kiện này đã có giao dịch, vui lòng xóa các giao dịch đang tồn tại trước.";
        #endregion

        #region Event Member Error
        public const string ErrorMessageDeleteEventMember = "Thành viên này đã có giao dịch trong sự kiện!";
        public const string ErrorMessageCalculateMemberShare = "Sự kiện không tồn tại hoặc sự kiện chưa hoàn thành.";
        public const string ErrorMessageOutEventGroup = "Bạn không thể rời nhóm khi đã có giao dịch trong sự kiện.";
        #endregion

        #region Base Error
        public const string ErrorMessageNotFound = "Không tìm thấy dữ liệu.";
		public const string ErrorMessageAlreadyExists = "Dữ liệu đã tồn tại.";
		public const string ErrorMessageNotFutureDate = "Ngày không được ở tương lai.";
		public const string ErrorMessageInvalidDateRange = "Khoảng thời gian không hợp lệ.";
		public const string ErrorMessageInvalidData = "Dữ liệu không hợp lệ.";
		public const string ErrorMessageConflictData = "Dữ liệu bị xung đột.";
		public const string ErrorMessageDateTime = "Dữ liệu thời gian không hợp lệ";
        #endregion

        #region Category Error
        public const string ErrorMessageDuplicateCategoryName = "Tên danh mục đã tồn tại:";
		public const string ErrorMessageCannotUpdateCategoryNotCreatedByYou = "Không thể update category không phải bạn tạo.";
        public const string ErrorMessageInvalidCategory = "Danh mục không hợp lệ.";
        public const string ErrorMessageNotSameFlow = "Không thể cập nhập danh mục khác dòng tiền.";
        public const string ErrorMessageCannotUpdateCategorySaving = "Không thể cập nhập với danh mục tiết kiệm";
        public const string ErrorMessageCannotUpdateCategoryDebt = "Không thể cập nhập danh mục khác khi giao dịch thuộc danh mục nợ.";
        public const string ErrorMessageCannotUpdateCategoryNotSameType = "Không thể cập nhập danh mục khác loại.";
        public const string CannotUpdateDueToExistingChild = "Không thể thêm danh mục cha vì danh mục này có danh mục con.";
		public const string ParentCategoryNotFound = "Danh mục cha không tồn tại.";
		public const string ParentHasChild = "Danh mục cha đã có con.";
		public const string ParentCategoryIsChild = "Danh mục cha là danh mục con.";
		public const string ParentIsItselt = "Category cannot be parent of itself";
		public const string CategoryHaveTransaction = "Không thể xóa Danh Mục, vì nó có Transaction";
        #endregion

        #region Transaction Error
        public const string ErrorMessageOnlyEventOrSaving = "Chỉ có thể thêm giao dịch cho sự kiện hoặc tiết kiệm.";
		public const string ErrorMessageEventInValid = "Sự kiện không hợp lệ HOẶC ngày giao dịch không trong thời gian sự kiện.";
		public const string ErrorMessageSavingInValid = "Tiết kiệm không hợp lệ.";
		public const string ErrorMessageCategoryNotSavingType = "Danh mục không phải là danh mục chuyển tiền tiết kiệm.";
		public const string ErrorMessageTransactionDateIsNull = "Loại lặp này không được chọn ngày diễn ra.";
		public const string ErrorMessageCannotDeleteExpenseInNonCashWallet = "Chỉ có thể xóa giao dịch chi tiêu trong ví tiền mặt.";
		public const string ErrorMessageUpdateNonCashInvalid = "Bạn không thể cập nhật thời gian hoặc tiền khi giao dịch không phải là ví tiền mặt";
        public const string ErrorMessageEventCompletedCannotUpdate = "Bạn không thể cập nhật giao dịch thuộc sự kiện đã hoàn thành.";
        public const string ErrorMessageDebtCannotChange = "Bạn không thể đổi chủ/người nợ của giao dịch.";
        public const string ErrorMessageUpdateTransactionDateBankWallet = "Bạn không thể cập nhập ngày giao dịch của giao dịch thuộc ví liên kết.";
        public const string ErrorMessageUpdateAmountBankWallet = "Bạn không thể cập nhập số tiền của giao dịch thuộc ví liên kết.";
        #endregion

        #region Report Error
        public const string ErrorMessageAlreadyReportTypeName = "Tên Report Typy đã tồn tại.";
        public const string ErrorMessageCannotUpdateReport = "Chỉ có thể cập nhật các báo cáo đang ở trạng thái 'Pending'.";
        public const string ErrorMessageNoAttachmentToDelete = "Báo cáo không có tệp đính kèm để xóa.";
		public const string ErrorMessageCannotDeleteReport = "Chỉ có thể xóa các báo cáo đang ở trạng thái 'Pending'.";
		public const string ErrorMessageCannotReplyReport = "Chỉ có thể phản hồi các báo cáo đang ở trạng thái 'Pending'.";
        #endregion

        #region Server Error
        public const string ErrorMessageInternalServerError = "Lỗi ở phía Server.";
        #endregion

        #region Server Error
        public const string ErrorMessageInvalidPeriodicTransactionDate = "Ngày kết thúc không được nhỏ hơn hoặc bằng ngày bắt đầu.";
		public const string ErrorMessageOnlyEndDateOrNumberOfRepetitions = "Chỉ được nhập ngày kết thúc hoặc số lần lặp lại.";
        #endregion

        #region Debt Error
        public const string ErrorMessageUpdateDebtAmount = "Số tiền không thể nhỏ hơn tổng tiền đã trả!";
        public const string ErrorMessageUpdateDebtAmountHasPaid = "Không thể cập nhập số tiền nợ khi đã trả/thu.";
        #endregion

        #region Wallet Error
        public const string ErrorMessageWalletTypeNameExisted = "Tên WalletType này đã được tồn tại.";
		public const string ErrorMessageBankWalletExisted = "Ngân hàng này đã liên kết với ví khác hoặc không tồn tại.";
		public const string ErrorMessageWalletOfTypeExisted = "Ví loại này đã được tạo.";
		public const string ErrorMessageWalletNameExisted = "Tên ví này đã được sử dụng.";
		public const string ErrorMessageCannotRemoveBankFromWallet = "Không thể xóa ngân hàng khỏi ví.";
		public const string ErrorMessageCashWalletCannotHaveBank = "Ví tiền mặt không thể có ngân hàng.";
		public const string ErrorMessageBankWalletMustHaveBank = "Tất cả loại ví không phải ví tiền mặt phải có ngân hàng.";
		public const string ErrorMessageWalletInSavingGoal = "Ví này đang được sử dụng trong mục tiêu tiết kiệm.";
		public const string ErrorMessageInvalidWalletType = "Loại ví không hợp lệ.";
		public const string ErrorMessageCannotCreateCashWallet = "Ví tiền mặt là mặc định không thể tạo.";
		public const string ErrorMessageCannotDeleteCashWallet = "Ví tiền mặt là mặc định không thể xóa.";
		public const string ErrorMessageCannotUpdateBalanceNonCashWallet = "Chỉ có thể cập nhật số dư cho ví tiền mặt.";
		public const string ErrorMessageCashWalletNotFound = "Ví tiền mặt không tồn tại.";
        #endregion
    }
}
