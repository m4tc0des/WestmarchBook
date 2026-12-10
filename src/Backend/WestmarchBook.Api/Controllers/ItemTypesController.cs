using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WestmarchBook.Application.UseCases.ItemType.DeleteById;
using WestmarchBook.Application.UseCases.ItemType.GetAll;
using WestmarchBook.Application.UseCases.ItemType.GetById;
using WestmarchBook.Application.UseCases.ItemType.Register;
using WestmarchBook.Application.UseCases.ItemType.Update;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Api.Controllers;

[Route("[controller]")]
[ApiController]
[Authorize]
public class ItemTypesController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisterItemTypeJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RequestRegisterItemTypeJson request, [FromServices] IRegisterItemTypeUseCase useCase)
    {
        var result = await useCase.Execute(request);
        return Created(string.Empty, result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IList<ResponseItemTypeJson>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromServices] IGetAllItemTypesUseCase useCase)
    {
        var result = await useCase.Execute();
        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResponseItemTypeJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] int id, [FromServices] IGetItemTypeByIdUseCase useCase)
    {
        var result = await useCase.Execute(id);
        return Ok(result);
    }

    [HttpPatch("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateById([FromRoute] int id, [FromBody] RequestUpdateItemTypeJson request, [FromServices] IUpdateItemTypeUseCase useCase)
    {
        await useCase.Execute(id, request);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteById([FromRoute] int id, [FromServices] IDeleteItemTypeByIdUseCase useCase)
    {
        await useCase.Execute(id);
        return NoContent();
    }
}
