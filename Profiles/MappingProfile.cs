using AutoMapper;
using AvaliacaoQuestor.DTOs;
using AvaliacaoQuestor.Models;

namespace AvaliacaoQuestor.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<BancoCadastroDTO, Banco>();
            CreateMap<BoletoCadastroDTO, Boleto>();
        }
    }
}
