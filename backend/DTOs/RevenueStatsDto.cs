namespace backend.DTOs
{
    /// <summary>
    /// Executive financial summary of membership subscription revenue and transaction metrics.
    /// </summary>
    public class RevenueStatsDto
    {
        /// <summary>Gross revenue from all successful subscriptions in USD.</summary>
        public decimal TotalRevenue { get; set; }

        /// <summary>Gross revenue collected from Monthly subscriptions ($10/mo).</summary>
        public decimal MonthlyRevenue { get; set; }

        /// <summary>Gross revenue collected from Yearly / Annual subscriptions ($100/yr).</summary>
        public decimal YearlyRevenue { get; set; }

        /// <summary>Percentage of each subscription retained by Admin (10%).</summary>
        public int AdminCommissionPercentage { get; set; } = 10;

        /// <summary>Percentage of each subscription allocated to the Chef account (90%).</summary>
        public int ChefSharePercentage { get; set; } = 90;

        /// <summary>Net platform commission received by Admin (10% of TotalRevenue).</summary>
        public decimal AdminEarnings { get; set; }

        /// <summary>Admin 10% share earned from Monthly subscriptions ($1.00 per $10 pass).</summary>
        public decimal AdminMonthlyEarnings { get; set; }

        /// <summary>Admin 10% share earned from Yearly subscriptions ($10.00 per $100 pass).</summary>
        public decimal AdminYearlyEarnings { get; set; }

        /// <summary>Total revenue share allocated to the Chef account (90% of TotalRevenue).</summary>
        public decimal ChefPayoutTotal { get; set; }

        /// <summary>Chef 90% share earned from Monthly subscriptions ($9.00 per $10 pass).</summary>
        public decimal ChefMonthlyPayout { get; set; }

        /// <summary>Chef 90% share earned from Yearly subscriptions ($90.00 per $100 pass).</summary>
        public decimal ChefYearlyPayout { get; set; }

        /// <summary>Display name of the Chef account receiving the 90% culinary share.</summary>
        public string ChefAccountName { get; set; } = "Resident Chef Account";

        /// <summary>Total number of successful payment transactions.</summary>
        public int TotalTransactions { get; set; }

        /// <summary>Count of Monthly plan payment transactions.</summary>
        public int MonthlyTransactionsCount { get; set; }

        /// <summary>Count of Yearly plan payment transactions.</summary>
        public int YearlyTransactionsCount { get; set; }

        /// <summary>Number of member accounts with currently active subscriptions.</summary>
        public int ActiveSubscribersCount { get; set; }

        /// <summary>Number of active subscribers currently on the Monthly plan.</summary>
        public int MonthlySubscribersCount { get; set; }

        /// <summary>Number of active subscribers currently on the Yearly plan.</summary>
        public int YearlySubscribersCount { get; set; }

        /// <summary>Number of member accounts with expired or inactive subscriptions.</summary>
        public int ExpiredSubscribersCount { get; set; }

        /// <summary>Total registered accounts with Member role.</summary>
        public int TotalMembersCount { get; set; }

        /// <summary>Monthly plan unit price ($10.00).</summary>
        public decimal MonthlyPlanPrice { get; set; } = 10.00m;

        /// <summary>Yearly plan unit price ($100.00).</summary>
        public decimal YearlyPlanPrice { get; set; } = 100.00m;

        /// <summary>Destination merchant account receiving all settled subscription funds.</summary>
        public string SettlementAccountName { get; set; } = "Chef James Thew Culinary Atelier (Platform Merchant Treasury)";

        /// <summary>Active payment processing mode (e.g., SIMULATED_SANDBOX or MICROSERVICES_SIMULATED_SANDBOX).</summary>
        public string PaymentGatewayMode { get; set; } = "SIMULATED_SANDBOX";

        /// <summary>Human-readable explanation of how subscription funds are split between Admin and Chef.</summary>
        public string SettlementPolicy { get; set; } =
            "Every Monthly ($10) and Yearly ($100) subscription is automatically split: 10% Admin Platform Commission and 90% Chef Culinary Share.";

        /// <summary>Audit list of recent membership transactions.</summary>
        public List<PaymentTransactionDto> RecentTransactions { get; set; } = new();
    }

    /// <summary>
    /// Details of a single membership subscription payment transaction.
    /// </summary>
    public class PaymentTransactionDto
    {
        public int PaymentId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PlanType { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal AdminShareAmount { get; set; }
        public decimal ChefShareAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// Subscriber metrics, gross subscription revenue, and 90% net payout summary for the Chef account.
    /// </summary>
    public class ChefRevenueStatsDto
    {
        public string ChefAccountName { get; set; } = string.Empty;
        public int ChefSharePercentage { get; set; } = 90;
        public int AdminCommissionPercentage { get; set; } = 10;

        /// <summary>Total registered Member accounts.</summary>
        public int TotalSubscribersCount { get; set; }

        /// <summary>Members with an active paid subscription.</summary>
        public int ActiveSubscribersCount { get; set; }

        /// <summary>Members with an expired subscription.</summary>
        public int ExpiredSubscribersCount { get; set; }

        /// <summary>Active subscribers on Monthly pass.</summary>
        public int MonthlySubscribersCount { get; set; }

        /// <summary>Active subscribers on Yearly pass.</summary>
        public int YearlySubscribersCount { get; set; }

        /// <summary>Total completed subscription purchases (registrations + renewals).</summary>
        public int TotalTransactions { get; set; }
        public int MonthlyTransactionsCount { get; set; }
        public int YearlyTransactionsCount { get; set; }

        /// <summary>100% gross subscription income collected from subscribers.</summary>
        public decimal TotalGrossRevenue { get; set; }
        public decimal MonthlyGrossRevenue { get; set; }
        public decimal YearlyGrossRevenue { get; set; }

        /// <summary>Net amount received by the Chef account (90% of TotalGrossRevenue).</summary>
        public decimal ChefNetEarnings { get; set; }
        public decimal ChefMonthlyEarnings { get; set; }
        public decimal ChefYearlyEarnings { get; set; }

        /// <summary>Platform commission retained by Admin (10% of TotalGrossRevenue).</summary>
        public decimal AdminPlatformFeeTotal { get; set; }

        public decimal MonthlyPlanPrice { get; set; } = 10.00m;
        public decimal YearlyPlanPrice { get; set; } = 100.00m;
        public decimal ChefMonthlyRewardPerPass { get; set; } = 9.00m;
        public decimal ChefYearlyRewardPerPass { get; set; } = 90.00m;

        public string PaymentGatewayMode { get; set; } = "SIMULATED_SANDBOX";
        public string SettlementPolicy { get; set; } =
            "You receive 90% of every Monthly ($9.00 / $10.00) and Annual ($90.00 / $100.00) membership subscription; 10% goes to Admin platform operations.";

        public List<ChefSubscriptionTransactionDto> RecentTransactions { get; set; } = new();
    }

    public class ChefSubscriptionTransactionDto
    {
        public int PaymentId { get; set; }
        public string SubscriberName { get; set; } = string.Empty;
        public string PlanType { get; set; } = string.Empty;
        public decimal GrossAmount { get; set; }
        public decimal ChefEarnedAmount { get; set; }
        public decimal AdminFeeAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
