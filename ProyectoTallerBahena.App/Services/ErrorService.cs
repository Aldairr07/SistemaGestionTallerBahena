using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Services
{
    public class ErrorService
    {
        private readonly IJSRuntime _js;

        public ErrorService(IJSRuntime js)
        {
            _js = js;
        }

        public async Task ManejarError(Func<Task> accion)
        {
            try
            {
                await accion();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                bool reiniciar = await _js.InvokeAsync<bool>("mostrarErrorConOpciones");

                if (reiniciar)
                {
                    AppActions.ReiniciarApp();
                }
                else
                {
                    AppActions.CerrarApp();
                }
            }
        }
    }
}
