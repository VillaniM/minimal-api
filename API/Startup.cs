using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Dominio.Servicos;
using Infraestrutura.Db;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MinimalAPI.Dominio.DTOs;
using MinimalAPI.Dominio.Entidades;
using MinimalAPI.Dominio.Enuns;
using MinimalAPI.Dominio.Interfaces;
using MinimalAPI.Dominio.ModelViews;
using MinimalAPI.ModelViews;

namespace MinimalAPI
{

    public class Startup
    {
        private readonly string key;

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;

            key = Configuration.GetSection("Jwt").ToString();
            if (string.IsNullOrEmpty(key))
            {
                throw new Exception("Chave JWT não encontrada nas configurações.");
            }
        }

        public IConfiguration Configuration { get; set; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

            services.AddAuthorization();

            services.AddScoped<IAdministradorServico, AdministradorServico>();
            services.AddScoped<IVeiculoServico, VeiculoServico>();

            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Insira o token JWT"
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] { }
                    }
                });
            });
            services.AddDbContext<DbContexto>(options =>
            {
                var stringConexao = Configuration.GetConnectionString("Mysql")?.ToString();
                if (!string.IsNullOrEmpty(stringConexao))
                {
                    options.UseMySql(
                        stringConexao,
                        ServerVersion.AutoDetect(stringConexao));
                }
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                #region Home
                endpoints.MapGet("/", () => Results.Json(new Home())).AllowAnonymous().WithTags("Home");
                #endregion

                #region Administradores

                string GerarTokenJwt(Administrador administrador)
                {
                    if (string.IsNullOrEmpty(key))
                    {
                        throw new Exception("Chave JWT não encontrada nas configurações.");
                    }

                    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
                    var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                    var claims = new List<Claim>
                    {
                        new Claim("Email", administrador.Email),
                        new Claim("Perfil", administrador.Perfil),
                        new Claim(ClaimTypes.Role, administrador.Perfil)

                    };

                    var token = new JwtSecurityToken(
                        claims: claims,
                        expires: DateTime.Now.AddDays(1),
                        signingCredentials: credentials
                    );

                    return new JwtSecurityTokenHandler().WriteToken(token);
                }

                endpoints.MapPost("/administradores/login", ([FromBody] LoginDTO login, IAdministradorServico administradorServico) =>
                {
                    var adm = administradorServico.Login(login);
                    if (adm != null)
                    {
                        string token = GerarTokenJwt(adm);
                        return Results.Ok(new AdministradorLogado
                        {
                            Email = adm.Email,
                            Perfil = adm.Perfil,
                            Token = token
                        });
                    }
                    else
                    {
                        return Results.Unauthorized();
                    }
                }).AllowAnonymous().WithTags("Administradores");
                endpoints.MapPost("/administradores", ([FromBody] AdministradorDTO administradorDTO, IAdministradorServico administradorServico) =>
                {
                    var validacao = new ErrosDeValidacao
                    {
                        Mensagem = new List<string>()
                    };
                    if (string.IsNullOrEmpty(administradorDTO.Email))
                    {
                        validacao.Mensagem.Add("O email do administrador é obrigatório.");
                    }
                    if (administradorDTO.Perfil == null)
                    {
                        validacao.Mensagem.Add("O perfil do administrador é obrigatório.");
                    }
                    if (string.IsNullOrEmpty(administradorDTO.Senha))
                    {
                        validacao.Mensagem.Add("A senha do administrador é obrigatória.");
                    }

                    if (validacao.Mensagem.Count > 0)
                    {
                        return Results.BadRequest(validacao);
                    }

                    var administrador = new Administrador
                    {
                        Perfil = administradorDTO.Perfil.ToString() ?? Perfil.Usuario.ToString(),
                        Email = administradorDTO.Email,
                        Senha = administradorDTO.Senha
                    };

                    administradorServico.Incluir(administrador);
                    return Results.Created($"/administrador/{administrador.Id}", new AdministradorModelView
                    {
                        Id = administrador.Id,
                        Email = administrador.Email,
                        Perfil = administrador.Perfil
                    });
                }).RequireAuthorization()
                .RequireAuthorization(new AuthorizeAttribute{ Roles = "Adm"})
                .WithTags("Administradores");

                endpoints.MapGet("/administradores", ([FromQuery] int? pagina, IAdministradorServico administradorServico) =>
                {
                    var adms = new List<AdministradorModelView>();  
                    var administradores = administradorServico.Todos(pagina);
                    foreach (var adm in administradores)
                    {
                        adms.Add(new AdministradorModelView
                        {
                            Id = adm.Id,
                            Email = adm.Email,
                            Perfil = adm.Perfil
                        });
                    }
                    return Results.Ok(adms);
                }).RequireAuthorization()
                .RequireAuthorization(new AuthorizeAttribute{ Roles = "Adm"})
                .WithTags("Administradores");

                endpoints.MapGet("/administradores/{id}", ([FromRoute] int? id, IAdministradorServico administradorServico) =>
                {
                    var administrador = administradorServico.BuscarPorId(id ?? 0);
                    if (administrador == null)
                    {
                        return Results.NotFound();
                    }
                    return Results.Ok(new AdministradorModelView
                    {
                        Id = administrador.Id,
                        Email = administrador.Email,
                        Perfil = administrador.Perfil
                    });
                }).RequireAuthorization()
                .RequireAuthorization(new AuthorizeAttribute{ Roles = "Adm"})
                .WithTags("Administradores");

                #endregion

                #region Veiculos
                ErrosDeValidacao validaDTO(VeiculoDTO veiculoDTO)
                {
                    var validacao = new ErrosDeValidacao
                    {
                        Mensagem = new List<string>()
                    };

                    if (string.IsNullOrEmpty(veiculoDTO.Nome))
                    {
                        validacao.Mensagem.Add("O nome do veículo é obrigatório.");
                    }

                    if (string.IsNullOrEmpty(veiculoDTO.Marca))
                    {
                        validacao.Mensagem.Add("A marca do veículo é obrigatória.");
                    }

                    if (veiculoDTO.Ano <= 0)
                    {
                        validacao.Mensagem.Add("O ano do veículo deve ser um número positivo.");
                    }

                    return validacao;
                }


                endpoints.MapPost("/veiculos", ([FromBody] VeiculoDTO veiculoDTO, IVeiculoServico veiculoServico) =>
                {
                    var validacao = validaDTO(veiculoDTO);

                    if (validacao.Mensagem.Count > 0)
                    {
                        return Results.BadRequest(validacao);
                    }

                    var veiculo = new Veiculo
                    {
                        Nome = veiculoDTO.Nome,
                        Marca = veiculoDTO.Marca,
                        Ano = veiculoDTO.Ano
                    };

                    veiculoServico.Incluir(veiculo);
                    return Results.Created($"/veiculo/{veiculo.Id}", veiculo);

                }).RequireAuthorization()
                .RequireAuthorization(new AuthorizeAttribute{ Roles = "Adm,Usuario"})
                .WithTags("Veiculos");

                endpoints.MapGet("/veiculos", ([FromQuery] int? pagina, IVeiculoServico veiculoServico) =>
                {
                    var veiculos = veiculoServico.Todos(pagina);
                    return Results.Ok(veiculos);
                }).RequireAuthorization()
                .RequireAuthorization(new AuthorizeAttribute{ Roles = "Adm,Usuario"})
                .WithTags("Veiculos");

                endpoints.MapGet("/veiculos/{id}", ([FromRoute] int? id, IVeiculoServico veiculoServico) =>
                {
                    var veiculo = veiculoServico.BuscarPorId(id ?? 0);
                    if (veiculo == null)
                    {
                        return Results.NotFound();
                    }
                    return Results.Ok(veiculo);
                }).RequireAuthorization()
                .RequireAuthorization(new AuthorizeAttribute{ Roles = "Adm,Usuario"})
                .WithTags("Veiculos");

                endpoints.MapPut("/veiculos/{id}", ([FromRoute] int? id, VeiculoDTO veiculoDTO, IVeiculoServico veiculoServico) =>
                {
                    var veiculo = veiculoServico.BuscarPorId(id ?? 0);
                    if (veiculo == null)
                    {
                        return Results.NotFound();
                    }

                    var validacao = validaDTO(veiculoDTO);

                    if (validacao.Mensagem.Count > 0)
                    {
                        return Results.BadRequest(validacao);
                    }

                    veiculo.Nome = veiculoDTO.Nome;
                    veiculo.Marca = veiculoDTO.Marca;
                    veiculo.Ano = veiculoDTO.Ano;

                    veiculoServico.Atualizar(id ?? 0, veiculo);
                    
                    return Results.Ok(veiculo);
                }).RequireAuthorization()
                .RequireAuthorization(new AuthorizeAttribute{ Roles = "Adm"})
                .WithTags("Veiculos");

                endpoints.MapDelete("/veiculos/{id}", ([FromRoute] int? id, IVeiculoServico veiculoServico) =>
                {
                    var veiculo = veiculoServico.BuscarPorId(id ?? 0);
                    if (veiculo == null)
                    {
                        return Results.NotFound();
                    }

                    veiculoServico.Apagar(veiculo);
                    
                    return Results.NoContent();
                }).RequireAuthorization()
                .RequireAuthorization(new AuthorizeAttribute{ Roles = "Adm"})
                .WithTags("Veiculos");
                #endregion
            });

        }
    }
}