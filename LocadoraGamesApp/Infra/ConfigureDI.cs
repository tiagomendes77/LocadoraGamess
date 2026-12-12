using AutoMapper;

using LocadoraGamesApp.Cadastros;
using LocadoraGamesApp.Models;
using LocadoraGamesDomain;
using LocadoraGamesRepository.Base;
using LocadoraGamesRepository.Context;
using LocadoraGamesService.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace LocadoraGamesApp.Infra
{



    public static class ConfigureDI
    {
        public static IServiceProvider? ServiceProvider;

        public static void Configure()
        {
            var services = new ServiceCollection();

            // Banco de Dados (lê a conexão do ConfigDB.txt)
            var strCon = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Config", "ConfigDB.txt")).Trim();
            services.AddDbContext<MyDBContext>(options => options.UseNpgsql(strCon));

            //   Repositórios

            services.AddScoped<IBaseRepository<Cliente>, BaseRepository<Cliente>>();
            services.AddScoped<IBaseRepository<Funcionario>, BaseRepository<Funcionario>>();
            services.AddScoped<IBaseRepository<Produto>, BaseRepository<Produto>>();
            services.AddScoped<IBaseRepository<Locacao>, BaseRepository<Locacao>>();
            services.AddScoped<IBaseRepository<ItemLocacao>, BaseRepository<ItemLocacao>>();

            // Serviços
            services.AddScoped<IBaseService<Cliente>, BaseService<Cliente>>();
            services.AddScoped<IBaseService<Funcionario>, BaseService<Funcionario>>();
            services.AddScoped<IBaseService<Produto>, BaseService<Produto>>();
            services.AddScoped<IBaseService<Locacao>, BaseService<Locacao>>();
            services.AddScoped<IBaseService<ItemLocacao>, BaseService<ItemLocacao>>();

            // AutoMapper
            var mapperConfig = new MapperConfiguration(config =>
            {
                
                config.CreateMap<Locacao, LocacaoViewModel>()
                    .ForMember(dest => dest.ClienteNome, opt => opt.MapFrom(src => src.Cliente != null ? src.Cliente.Nome : ""))
                    .ForMember(dest => dest.FuncionarioNome, opt => opt.MapFrom(src => src.Funcionario != null ? src.Funcionario.Nome : ""))
                    .ForMember(dest => dest.QtdItens, opt => opt.MapFrom(src => src.Itens.Count))
                    .ForMember(dest => dest.TotalDiarias, opt => opt.MapFrom(src => src.Itens.Sum(i => i.ValorDiaria)));
            }, NullLoggerFactory.Instance);

            services.AddSingleton(mapperConfig.CreateMapper());

            // Formulários
            
            services.AddTransient<CadastroCliente>();
            services.AddTransient<CadastroFuncionario>();
            services.AddTransient<CadastroProduto>();
            services.AddTransient<CadastroLocacao>();

            ServiceProvider = services.BuildServiceProvider();
      
        }
   
    }
}
