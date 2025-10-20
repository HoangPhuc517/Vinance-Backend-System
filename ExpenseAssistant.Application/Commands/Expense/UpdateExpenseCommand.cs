using ExpenseAssistant.Application.DTOs.Requests.Expense;
using ExpenseAssistant.Application.DTOs.Responses.Expense;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseAssistant.Application.Commands.Expense
{
    public class UpdateExpenseCommand : IRequest<ExpenseDetailResponse>
    {
        public Guid expenseId;
        public UpdateExpenseRequest updateExpenseRequest;
        public UpdateExpenseCommand(UpdateExpenseRequest updateExpenseRequest, Guid expenseId)
        {
            this.updateExpenseRequest = updateExpenseRequest;
            this.expenseId = expenseId;
        }
    }
}
