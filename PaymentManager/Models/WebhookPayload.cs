using System;
using System.Collections.Generic;

namespace PaymentManager.Models
{
    public class WebhookPayload
    {
        public string Id { get; set; } = string.Empty;
        public bool IsTest { get; set; }
        public string Event { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public WebhookData Data { get; set; } = new WebhookData();
    }

    public class WebhookData
    {
        public List<HookProduct> Products { get; set; } = new List<HookProduct>();
        public Buyer Buyer { get; set; } = new Buyer();
        public Seller Seller { get; set; } = new Seller();
        public List<Commission> Commissions { get; set; } = new List<Commission>();
        public Purchase Purchase { get; set; } = new Purchase();
        public List<Subscription> Subscriptions { get; set; } = new List<Subscription>();
        public Offer Offer { get; set; } = new Offer();
        public Utm Utm { get; set; } = new Utm();
        public DeviceInfo DeviceInfo { get; set; } = new DeviceInfo();
    }

    public class HookProduct
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }

    public class Buyer
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Document { get; set; } = string.Empty;
        public Address Address { get; set; } = new Address();
    }

    public class Address
    {
        public string ZipCode { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string StreetNumber { get; set; } = string.Empty;
        public string Complement { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
    }

    public class Seller
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class Commission
    {
        public double Value { get; set; }
        public string Source { get; set; } = string.Empty;
        public List<CommissionDetail>? Details { get; set; }
    }

    public class CommissionDetail
    {
        public string ReceiverId { get; set; } = string.Empty;
        public double Amount { get; set; }
        public string ReceiverEmail { get; set; } = string.Empty;
    }

    public class Purchase
    {
        public int Recurrency { get; set; }
        public Price OriginalPrice { get; set; } = new Price();
        public Price Price { get; set; } = new Price();
        public Payment Payment { get; set; } = new Payment();
        public Affiliate Affiliate { get; set; } = new Affiliate();
        public Pix Pix { get; set; } = new Pix();
    }

    public class Price
    {
        public double Value { get; set; }
    }

    public class Payment
    {
        public int NumberOfInstallments { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
    }

    public class Affiliate
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class Pix
    {
        public string QrCode { get; set; } = string.Empty;
        public string QrCodeText { get; set; } = string.Empty;
    }

    public class Subscription
    {
        public string Id { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public DateTime ExpiredDate { get; set; }
    }

    public class Offer
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }

    public class Utm
    {
        public string UtmSource { get; set; } = string.Empty;
        public string UtmMedium { get; set; } = string.Empty;
        public string UtmCampaign { get; set; } = string.Empty;
        public string UtmTerm { get; set; } = string.Empty;
        public string UtmContent { get; set; } = string.Empty;
    }

    public class DeviceInfo
    {
        public string UserAgent { get; set; } = string.Empty;
        public string Ip { get; set; } = string.Empty;
    }
}
