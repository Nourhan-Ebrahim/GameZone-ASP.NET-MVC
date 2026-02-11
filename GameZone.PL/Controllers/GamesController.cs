using AutoMapper;
using Castle.Components.DictionaryAdapter.Xml;
using GameZone.BLL.DTOS;
using GameZone.BLL.Services.Interfaces;
using GameZone.DAL.Data.Contexts;
using GameZone.PL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GameZone.PL.Controllers
{
    public class GamesController  : Controller
    {
        private readonly IGameService _gameService;
        private readonly ApplicationDBContext _dbContext;
        private readonly IMapper _mapper;

        public GamesController(IGameService gameService,ApplicationDBContext dbContext,IMapper mapper)
        {
            _gameService = gameService;
           _dbContext = dbContext;
            _mapper = mapper;
        }
        #region Index
        public async Task<IActionResult> Index()
        {
            var games = await _dbContext.Games
                .Include(g => g.Category)
                .Include(g => g.Device)
                .ToListAsync();

            var gameDTOs = _mapper.Map<IEnumerable<GameDTO>>(games);

            return View(gameDTOs);
        }
        #endregion
        #region Create

        [HttpGet]
        public IActionResult Create()
        {
            CreateGameDTO gameDTO = new()
            {
                Categories = _dbContext.Catgories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .OrderBy(c => c.Text)
                .ToList(),
                Devices = _dbContext.Devices.Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.Name })
                .OrderBy(d => d.Text)
                .ToList(),

            };

            return View(gameDTO);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateGameDTO createGameDTO)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int result = await _gameService.Create(createGameDTO);
                    if (result > 0)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                    ModelState.AddModelError(string.Empty, "Game can not be created");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return View(createGameDTO);
        }

        #endregion

        #region Details
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var game = await _gameService.GetById(id.Value);
            return View(game);
        }
        #endregion
        #region Edit
        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue) return BadRequest();

            var game = await _gameService.GetById(id.Value);
            if (game == null) return NotFound();

            var model = new EditGameFormViewModel
            {
                Id = game.Id,
                Name = game.Name,
                CategoryId = game.CategoryId,
                Description = game.Description,
                CurrentCover = game.Cover,
                SelectedDevices = game.Devices.Select(d => d.Id).ToList(),

                Categories = await _dbContext.Catgories
                    .Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name
                    }).ToListAsync(),

                Devices = await _dbContext.Devices
                    .Select(d => new SelectListItem
                    {
                        Value = d.Id.ToString(),
                        Text = d.Name
                    }).ToListAsync()
            };

            return View(model);
        }

        [HttpPost]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditGameFormViewModel model, [FromRoute] int? id)
        {
            if (!id.HasValue || id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                model.Categories = await _dbContext.Catgories
                    .Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name
                    }).ToListAsync();

                model.Devices = await _dbContext.Devices
                    .Select(d => new SelectListItem
                    {
                        Value = d.Id.ToString(),
                        Text = d.Name
                    }).ToListAsync();

                return View(model);
            }

            int result = await _gameService.Update(new UpdatedGameDTO
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
                CategoryId = model.CategoryId,  
                Cover = model.Cover,
                CurrentCover = model.CurrentCover,
                SelectedDevices = model.SelectedDevices
            });

            if (result > 0)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, "Game cannot be updated");
            return View(model);
        }

        #endregion
        #region Delete
        [HttpPost]
        public async Task< IActionResult> Delete(int id)
        {
            if (id == 0) return BadRequest();
            try
            {
                bool isDelete = await _gameService.Delete(id);
                if (isDelete)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Game can not be Deleted");
                }
            }
            catch (Exception ex)
            {
               
      
                    return View($"ViewError");
                

            }
            return RedirectToAction(nameof(Delete), new { id });
        }
        #endregion
    }
}
