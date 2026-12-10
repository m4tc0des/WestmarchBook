using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WestmarchBook.Application.UseCases.Language.DeleteById;
using WestmarchBook.Application.UseCases.Language.GetAll;
using WestmarchBook.Application.UseCases.Language.GetById;
using WestmarchBook.Application.UseCases.Language.Register;
using WestmarchBook.Application.UseCases.Language.Update;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Api.Controllers;

[Route("[controller]")]
[ApiController]
[Authorize]
public class LanguagesController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisterLanguageJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RequestRegisterLanguageJson request, [FromServices] IRegisterLanguageUseCase useCase)
    {
        var result = await useCase.Execute(request);
        return Created(string.Empty, result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IList<ResponseLanguageJson>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromServices] IGetAllLanguagesUseCase useCase)
    {
        var result = await useCase.Execute();
        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResponseLanguageJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] int id, [FromServices] IGetLanguageByIdUseCase useCase)
    {
        var result = await useCase.Execute(id);
        return Ok(result);
    }

    [HttpPatch("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateById([FromRoute] int id, [FromBody] RequestUpdateLanguageJson request, [FromServices] IUpdateLanguageUseCase useCase)
    {
        await useCase.Execute(id, request);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteById([FromRoute] int id, [FromServices] IDeleteLanguageByIdUseCase useCase)
    {
        await useCase.Execute(id);
        return NoContent();
    }
}
