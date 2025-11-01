using GredProject.Services.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GredProject.Services.Services
{
    public class ServiceManager(Func<IAuthServices> _authService ) : IServiceManager
    {
        public IAuthServices AuthServices => _authService.Invoke();

  

    
    }
}
