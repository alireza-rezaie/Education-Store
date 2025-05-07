using Application.Contracts;
using Application.Dtos.Account;
using Application.Dtos.OrderDto;
using Application.Dtos.ParcelsDto;
using Application.Features.Orders.Commands.Create;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities.BasketEntity;
using Domain.Entities.Identity;
using Domain.Entities.Parcels;
using Domain.Enums;
using Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Parcels.Commands.Create
{
    public class CreateParcelCommand : IRequest<ParcelDto>
    {
        public int StateSourceCode { get; set; }
        public int CitySourceCode { get; set; }
        public int StateDestCode { get; set; }
        public int CityDestCode { get; set; }
        public int DestCode { get; set; }

        public int BoxSize { get; set; }
        public int ParcelPrice { get; set; }

        public int SeviceType { get; set; }
        public int ParcelContent { get; set; }

        public Sender Senders { get; set; }
        public Receiver Receivers { get; set; }


    }
    public class CreateParcelCommandHandler : IRequestHandler<CreateParcelCommand, ParcelDto>
    {


        private readonly IBasketRepository _basketRepository;
        private readonly IConfiguration _configuration;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOWork;
        private readonly UserManager<User> _userManager;

        public CreateParcelCommandHandler(IBasketRepository basketRepository, IConfiguration configuration,
            ICurrentUserService currentUserService, IMapper mapper, IUnitOfWork unitOWork, UserManager<User> userManager)
        {
            _basketRepository = basketRepository;
            _configuration = configuration;
            _currentUserService = currentUserService;
            _mapper = mapper;
            _unitOWork = unitOWork;
            _userManager = userManager;


        }

        public async Task<ParcelDto> Handle(CreateParcelCommand request, CancellationToken cancellationToken)
        {
            //CreateUniqueCode
            string UniqueCode = "205551420000548551422545";
            //TakeTotalPrice
            int TotalPrice = 516793;

            //Request
            var parcel = new Parcel()
            {
                Uniquecode = UniqueCode,
                StateSourceCode = request.StateSourceCode,
                CitySourceCode = request.CitySourceCode,
                StateDestCode = request.StateDestCode,
                CityDestCode = request.CityDestCode,
                BoxSize = request.BoxSize,
                //ParcelPrice = ParcelPrice,
                TotalPrice = TotalPrice,
                //PostPrice = PostPrice,
                //PostFare = PostFare,
                //InsurancePrice = InsurancePrice,
                //Tax = Tax,
                //SendplacePrice = SendplacePrice,
                //SmsPrice = SmsPrice,
                //NonstandardPrice = NonstandardPrice,
                //BoxPrice = request.BoxPrice,
                SeviceType = request.SeviceType,
                ParcelContent = request.ParcelContent,
                Senders = request.Senders,
                Receivers = request.Receivers,
                PictureUrl = "PictureUrl",
                //Authority = true
                CreatedBy = _currentUserService.UserId
            };
            var result = await _unitOWork.Repository<Parcel>().AddAsync(parcel, cancellationToken);
            if (result == null) throw new BadRequestEntityException("ثبت مرسوله شما با شکست روبرو شد لطفا مجدد تلاش کنید");
            await _unitOWork.Save(cancellationToken);
            var model = _mapper.Map<ParcelDto>(result);
            return model;

        }


    }
}
