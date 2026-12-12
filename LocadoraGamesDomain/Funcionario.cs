using LocadoraGamesDomain.Base;

namespace LocadoraGamesDomain
{
    public class Funcionario : BaseEntity
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
