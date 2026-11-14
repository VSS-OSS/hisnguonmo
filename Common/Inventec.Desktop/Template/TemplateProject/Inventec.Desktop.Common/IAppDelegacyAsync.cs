using System.Threading.Tasks;
namespace Inventec.Desktop.Common
{
    interface IAppDelegacyAsync
    {
        Task<object> Execute();
    }
}
