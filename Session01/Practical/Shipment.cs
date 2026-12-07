namespace Session01.Practical
{
    public class Shipment
    {
        #region Private Fields
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination;
        #endregion

        #region Properties

        // Read-only from outside: public getter, private setter with validation
        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
                // invalid -> keep previous valid value
            }
        }

        // Read/write with validation
        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        // Read/write with validation
        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        // Public getter, private setter
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        // Public read/write
        public DeliveryAddress Destination
        {
            get { return _destination; }
            set { _destination = value; }
        }

        // Calculated on request, not stored in a field
        public decimal EstimatedCost
        {
            get { return DeliveryFee + (decimal)(Weight * 5); }
        }

        #endregion
    }
}
