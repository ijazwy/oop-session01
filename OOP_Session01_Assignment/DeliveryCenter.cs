using System;

namespace OOP_Session01_Assignment
{
public struct DeliveryCenter
{
    // Array to store 10 shipments
    private Shipment[] _shipments;

    // Constructor
    public DeliveryCenter()
    {
        _shipments = new Shipment[10];
    }

    // 1. Integer indexer
    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < _shipments.Length)
            {
                return _shipments[index];
            }

            return default;
        }

        set
        {
            if (index >= 0 && index < _shipments.Length)
            {
                _shipments[index] = value;
            }
        }
    }

    // 2. String indexer
    public Shipment this[string trackingCode]
    {
        get
        {
            foreach (Shipment shipment in _shipments)
            {
                if (shipment.TrackingCode == trackingCode)
                {
                    return shipment;
                }
            }

            return default;
        }
    }

    // 3. AddShipment method
    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < _shipments.Length; i++)
        {
            // Find the first available position
            if (string.IsNullOrWhiteSpace(_shipments[i].TrackingCode))
            {
                _shipments[i] = shipment;
                return true;
            }
        }

        // No available positions
        return false;
    }
}
}
