using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WestmarchBook.Application.UseCases.SystemSetting.Get;
using WestmarchBook.Application.UseCases.SystemSetting.Update;
using WestmarchBook.Application.UseCases.SystemSetting.VerifyPassword;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Api.Controllers;

[Route("[controller]")]
[ApiController]
[Authorize]
public class SystemSettingsController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ResponseSystemSettingJson), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get([FromServices] IGetSystemSettingUseCase useCase)
    {
        var result = await useCase.Execute();
        return Ok(result);
    }

    [HttpPatch]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        [FromBody] RequestUpdateSystemSettingJson request,
        [FromServices] IUpdateSystemSettingUseCase useCase)
    {
        await useCase.Execute(request);
        return NoContent();
    }

    [HttpPost("verify-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyPassword(
        [FromBody] RequestVerifyCurrentUserPasswordJson request,
        [FromServices] IVerifyCurrentUserPasswordUseCase useCase)
    {
        await useCase.Execute(request);
        return NoContent();
    }
}
