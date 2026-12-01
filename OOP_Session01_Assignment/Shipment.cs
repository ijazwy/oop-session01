using System;

namespace OOP_Session01_Assignment
{
public struct Shipment
{
    // 1. Private fields
    private string _trackingCode;
    private string _description;
    private double _weight;
    private decimal _deliveryFee;

    // 2. Properties

    // Read-only from outside
    public string TrackingCode
    {
        get { return _trackingCode; }
    }

    // Read/write with validation
    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _description = value;
            }
        }
    }

    // Read/write with validation
    public double Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
            {
                _weight = value;
            }
        }
    }

    // Public getter, private setter
    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set { _deliveryFee = value; }
    }

    // Destination property
    public DeliveryAddress Destination { get; set; }

    // Calculated property (not stored)
    public decimal EstimatedCost
    {
        get { return DeliveryFee + ((decimal)Weight * 5); }
    }

    // 3. Constructor overloading

    // Constructor 1: Default values
    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, default)
    {
    }

    // Constructor 2: Custom values
    public Shipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("Invalid tracking code");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Invalid description");

        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than zero");

        if (deliveryFee <= 0)
            throw new ArgumentException("Delivery fee must be greater than zero");

        _trackingCode = trackingCode;
        _description = description;
        _weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    // 4. Update delivery fee
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }
    }

    // 5. Print shipment information
    public void PrintShipment()
    {
        Console.WriteLine("========== Shipment Information ==========");
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight}");
        Console.WriteLine($"Delivery Fee: {DeliveryFee}");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        Console.WriteLine("===========================================");
    }
}
}