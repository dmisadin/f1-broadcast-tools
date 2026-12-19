namespace RacingBroadcastTools.Domain.Common
{
    public interface IMergeable<T>
    {
        void MergeFrom(T source);
    }

}
