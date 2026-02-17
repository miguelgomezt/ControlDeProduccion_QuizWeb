using ControlDeProduccion_QuizWeb_MGT.Models;

namespace ControlDeProduccion_QuizWeb_MGT.Interface
{
    public interface IProduccionService
    {
        List<Produccion> GetAll(); 
        Produccion Get(Guid id);
        Produccion Create(Guid id);
        Produccion Update(Guid id, Produccion produccion);
        Produccion Delete(Guid id);

    }
}
