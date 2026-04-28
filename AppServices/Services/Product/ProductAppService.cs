using AutoMapper;
using MediatR;
using WaveTShirtDigitSell.AppServices.Contracts.Product;
using WaveTShirtDigitSell.Commands.Product;
using WaveTShirtDigitSell.DTO.Models.Product;
using WaveTShirtDigitSell.DTO.Models.Shared;
using WaveTShirtDigitSell.Queries.Product;

namespace WaveTShirtDigitSell.AppServices.Services.Product
{
    /// <summary>
    /// Application service for Product operations.
    /// Orchestrates business logic using MediatR commands and queries.
    /// </summary>
    public class ProductAppService : IProductAppService
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductAppService"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR mediator.</param>
        /// <param name="mapper">The AutoMapper instance.</param>
        public ProductAppService(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        /// <inheritdoc />
        public async Task<PagedResultDto<ProductResponseDto>> GetAllProductsAsync(GetProductsFilterDto filterDto)
        {
            var query = _mapper.Map<GetAllProductsQuery>(filterDto);
            return await _mediator.Send(query);
        }

        /// <inheritdoc />
        public async Task<ProductResponseDto> GetProductByIdAsync(int productId)
        {
            var query = new GetProductByIdQuery { ProductId = productId };
            return await _mediator.Send(query);
        }

        /// <inheritdoc />
        public async Task<Result<int>> CreateProductAsync(CreateProductRequestDto dto)
        {
            var command = _mapper.Map<CreateProductCommand>(dto);
            return await _mediator.Send(command);
        }

        /// <inheritdoc />
        public async Task<Result<int>> UpdateProductAsync(UpdateProductRequestDto dto)
        {
            var command = _mapper.Map<UpdateProductCommand>(dto);
            return await _mediator.Send(command);
        }

        /// <inheritdoc />
        public async Task<Result<bool>> DeleteProductAsync(int productId, string userId)
        {
            var deleteDto = new DeleteProductRequestDto { ProductId = productId, UserId = userId };
            var command = _mapper.Map<DeleteProductCommand>(deleteDto);
            return await _mediator.Send(command);
        }
    }
}
