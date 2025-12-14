using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Enums
{
    public class Enums
    {
        public enum OrderStatusTypeEnum
        {
            [Description("Payment Pending")]
            PaymentPending = 0,

            [Description("Pending")]
            Pending = 1,

            [Description("Processing")]
            Processing = 2,

            [Description("Shipped")]
            Shipped = 3,

            [Description("Delivered")]
            Delivered = 4,

            [Description("Cancelled")]
            Cancelled = 5,

            [Description("Returned")]
            Returned = 6
        }


    }
}
