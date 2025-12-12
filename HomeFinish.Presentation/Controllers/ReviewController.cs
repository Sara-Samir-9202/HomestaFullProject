using MediatR;
using Microsoft.AspNetCore.Mvc;
using HomeFinish.Application.Review.Commands;
using HomeFinish.Application.Review.DTOs;
using HomeFinish.Application.Review.Queries;

namespace HomeFinish.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReviewController(IMediator mediator)
        {
            _mediator = mediator;
        }


        /// <summary>
        ///  Create Review
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ReviewCreateDto dto)
        {
            var id = await _mediator.Send(new CreateReviewCommand { Dto = dto });
            return Ok(id);
        }


        /// <summary>
        /// Update Review
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ReviewUpdateDto dto)
        {
            var result = await _mediator.Send(new UpdateReviewCommand { ReviewId = id, Dto = dto });
            return result ? Ok() : NotFound();
        }


        /// <summary>
        ///  Delete Review
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteReviewCommand { ReviewId = id });
            return result ? Ok() : NotFound();
        }


        /// <summary>
        /// Get All Reviews
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllReviewsQuery());
            return Ok(result);
        }


        /// <summary>
        /// Get Review by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetReviewByIdQuery { ReviewId = id });

            return result != null ? Ok(result) : NotFound();
        }


        /// <summary>
        /// Get Reviews by Product
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetByProduct(int productId)
        {
            var result = await _mediator.Send(new GetReviewsByProductQuery { ProductId = productId });
            return Ok(result);
        }


        /// <summary>
        /// Get Reviews by Store
        /// </summary>
        /// <param name="storeId"></param>
        /// <returns></returns>
        [HttpGet("store/{storeId}")]
        public async Task<IActionResult> GetByStore(int storeId)
        {
            var result = await _mediator.Send(new GetReviewsByStoreQuery { StoreId = storeId });
            return Ok(result);
        }


        /// <summary>
        /// Get Reviews by User
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(string userId)
        {
            var result = await _mediator.Send(new GetReviewsByUserQuery { UserId = userId });
            return Ok(result);
        }

    }
}
