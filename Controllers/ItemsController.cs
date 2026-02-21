using David_Owens_4_4.Models;
using David_Owens_4_4.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace David_Owens_4_4.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = "BasicAuthentication")]
public class ItemsController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<ItemModel>> Get()
    {
        return Ok(ItemStore.GetAll());
    }

    [HttpPost]
    public IActionResult Post([FromBody] ItemModel item)
    {
        if (item == null ||
            string.IsNullOrWhiteSpace(item.ItemId) ||
            string.IsNullOrWhiteSpace(item.ItemName) ||
            string.IsNullOrWhiteSpace(item.ItemDescription))
        {
            return BadRequest("All fields are required.");
        }

        // Trim before saving
        item.ItemId = item.ItemId.Trim();
        item.ItemName = item.ItemName.Trim();
        item.ItemDescription = item.ItemDescription.Trim();

        ItemStore.Add(item);
        return Ok(item);
    }
}