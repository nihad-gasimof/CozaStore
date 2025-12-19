
namespace CozaStore.Base
{
    public class BaseEntity
    {
        public  Guid  Id{ get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        internal async Task<BaseEntity> AsTask()
        {
            throw new NotImplementedException();
        }
    }
}
