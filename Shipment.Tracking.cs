public abstract partial class Shipment : ITrackable
{
    public string TrackingStatus { get; protected set; } = "Ready";

    public virtual string GetTrackingStatus()
    {
        return TrackingStatus;
    }

    public void UpdateTrackingStatus(string newStatus)
    {
        if (!string.IsNullOrWhiteSpace(newStatus))
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }
    }

    partial void OnTrackingStatusChanged(string newStatus);
}