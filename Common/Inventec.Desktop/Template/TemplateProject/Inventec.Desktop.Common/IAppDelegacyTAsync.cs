using System.Threading.Tasks;
namespace Inventec.Desktop.Common
{
    interface IAppDelegacyTAsync
    {
        Task<T> Execute<T>();
    }
}
