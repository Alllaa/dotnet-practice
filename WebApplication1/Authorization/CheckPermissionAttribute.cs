using WebApplication1.Data;

namespace WebApplication1.Authorization
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple =false)]
    public class CheckPermissionAttribute : Attribute
    {
        public CheckPermissionAttribute(Permisson permisson)
        {
            Permisson = permisson;
        }
        public Permisson Permisson { get; }
    }
}
