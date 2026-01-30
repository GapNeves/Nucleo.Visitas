using AutoMapper;
using Nucleo.Visitas.AppService.DTOs;
using Nucleo.Visitas.Domain.Entities;

namespace Nucleo.Visitas.AppService.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Cliente, ClienteDto>();
            CreateMap<CreateClienteDto, Cliente>()
                .ConstructUsing(dto => new Cliente(dto.Nome, dto.Email, dto.Telefone));

            CreateMap<Imovel, ImovelDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (int)src.Status));
            CreateMap<CreateImovelDto, Imovel>()
                .ConstructUsing(dto => new Imovel(dto.Titulo, dto.Endereco, dto.Cidade, dto.Preco));

            CreateMap<Visita, VisitaDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (int)src.Status));
            CreateMap<CreateVisitaDto, Visita>()
                .ConstructUsing(dto => new Visita(dto.ClienteId, dto.ImovelId, dto.DataHora, dto.Observacao));
        }
    }
}
