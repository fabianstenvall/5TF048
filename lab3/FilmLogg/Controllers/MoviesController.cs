using FilmLogg.Models;
using FilmLogg.ViewModels;
using Microsoft.AspNetCore.Mvc;
using FilmLogg.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Npgsql;

namespace FilmLogg.Controllers;

public class MoviesController : Controller
{
    private readonly MovieDal _movieDal;
    private readonly StudioDal _studioDal;
    private readonly ActorDal _actorDal;

    public MoviesController(MovieDal movieDal, StudioDal studioDal, ActorDal actorDal)
    {
        _movieDal = movieDal;
        _studioDal = studioDal;
        _actorDal = actorDal;
    }

    public IActionResult Index(string? search, int? studioId, string? sortOrder)
    {
        var model = new MovieListViewModel
        {
            Movies = _movieDal.Search(search, studioId, sortOrder),
            Search = search,
            StudioId = studioId,
            SortOrder = sortOrder ?? "title",
            Studios = GetStudioList(),
            SortOptions = GetSortOptions()
        };

        return View(model);
    }

    private static List<SelectListItem> GetSortOptions()
    {
        return new List<SelectListItem>
    {
        new() { Value = "title", Text = "Titel A-Ö" },
        new() { Value = "title_desc", Text = "Titel Ö-A" },
        new() { Value = "year", Text = "Äldst först" },
        new() { Value = "year_desc", Text = "Nyast först" },
        new() { Value = "runtime", Text = "Kortast först" },
        new() { Value = "runtime_desc", Text = "Längst först" }
    };
    }

    public IActionResult Overview()
    {
        return View(_movieDal.GetOverview());
    }

    [HttpGet]
    public IActionResult Create()
    {
        var model = new MovieFormViewModel { Studios = GetStudioList() };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(MovieFormViewModel model)
    {
        if (ModelState.IsValid && _movieDal.Exists(model.Title.Trim(), model.ReleaseYear!.Value))
        {
            ModelState.AddModelError(nameof(model.Title),
                "Det finns redan en film med den titeln och det året.");
        }

        if (!ModelState.IsValid)
        {
            model.Studios = GetStudioList();
            return View(model);
        }

        var movie = new Movie
        {
            Title = model.Title.Trim(),
            ReleaseYear = model.ReleaseYear!.Value,
            RuntimeMinutes = model.RuntimeMinutes!.Value,
            StudioId = model.StudioId
        };

        try
        {
            int newId = _movieDal.Create(movie);
            TempData["Message"] = $"Filmen \"{movie.Title}\" lades till.";
            return RedirectToAction(nameof(Details), new { id = newId });
        }
        catch (NpgsqlException)
        {
            ModelState.AddModelError(string.Empty, "Filmen kunde inte sparas just nu. Försök igen senare.");
            model.Studios = GetStudioList();
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult CreateWithLead()
    {
        var model = new MovieWithLeadViewModel
        {
            Studios = GetStudioList(),
            Actors = GetAllActorList()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateWithLead(MovieWithLeadViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Studios = GetStudioList();
            model.Actors = GetAllActorList();
            return View(model);
        }

        var movie = new Movie
        {
            Title = model.Title.Trim(),
            ReleaseYear = model.ReleaseYear!.Value,
            RuntimeMinutes = model.RuntimeMinutes!.Value,
            StudioId = model.StudioId
        };

        try
        {
            int newId = _movieDal.AddMovieWithLead(movie, model.ActorId, model.RoleName.Trim());
            TempData["Message"] = $"Filmen \"{movie.Title}\" skapades med huvudroll.";
            return RedirectToAction(nameof(Details), new { id = newId });
        }
        catch (NpgsqlException)
        {
            ModelState.AddModelError(string.Empty, "Filmen kunde inte sparas. Ingenting har ändrats.");
            model.Studios = GetStudioList();
            model.Actors = GetAllActorList();
            return View(model);
        }
    }

    private List<SelectListItem> GetAllActorList()
    {
        return _actorDal.GetAll()
            .Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.FullName })
            .ToList();
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var movie = _movieDal.GetById(id);
        if (movie == null)
        {
            return NotFound();
        }

        var model = new MovieFormViewModel
        {
            Id = movie.Id,
            Title = movie.Title,
            ReleaseYear = movie.ReleaseYear,
            RuntimeMinutes = movie.RuntimeMinutes,
            StudioId = movie.StudioId,
            Studios = GetStudioList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(MovieFormViewModel model)
    {
        if (ModelState.IsValid && _movieDal.Exists(model.Title.Trim(), model.ReleaseYear!.Value, model.Id))
        {
            ModelState.AddModelError(nameof(model.Title),
                "Det finns redan en film med den titeln och det året.");
        }

        if (!ModelState.IsValid)
        {
            model.Studios = GetStudioList();
            return View(model);
        }

        var movie = new Movie
        {
            Id = model.Id,
            Title = model.Title.Trim(),
            ReleaseYear = model.ReleaseYear!.Value,
            RuntimeMinutes = model.RuntimeMinutes!.Value,
            StudioId = model.StudioId
        };

        if (!_movieDal.Update(movie))
        {
            return NotFound();
        }

        TempData["Message"] = $"Filmen \"{movie.Title}\" uppdaterades.";
        return RedirectToAction(nameof(Details), new { id = movie.Id });
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var movie = _movieDal.GetById(id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var movie = _movieDal.GetById(id);
        if (movie == null)
        {
            return NotFound();
        }

        _movieDal.Delete(id);

        TempData["Message"] = $"Filmen \"{movie.Title}\" raderades.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Cast(int id)
    {
        var movie = _movieDal.GetById(id);
        if (movie == null)
        {
            return NotFound();
        }

        var model = new CastManageViewModel { MovieId = id };
        FillCastModel(model, movie);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cast(CastManageViewModel model)
    {
        var movie = _movieDal.GetById(model.MovieId);
        if (movie == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            FillCastModel(model, movie);
            return View(model);
        }

        try
        {
            _movieDal.AddCast(model.MovieId, model.ActorId, model.RoleName.Trim());
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            ModelState.AddModelError(nameof(model.ActorId), "Skådespelaren medverkar redan i filmen.");
            FillCastModel(model, movie);
            return View(model);
        }

        TempData["Message"] = "Skådespelaren lades till.";
        return RedirectToAction(nameof(Cast), new { id = model.MovieId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveCast(int movieId, int actorId)
    {
        _movieDal.RemoveCast(movieId, actorId);
        TempData["Message"] = "Skådespelaren togs bort från filmen.";
        return RedirectToAction(nameof(Cast), new { id = movieId });
    }

    private void FillCastModel(CastManageViewModel model, Movie movie)
    {
        model.MovieTitle = movie.Title;
        model.Cast = _movieDal.GetCast(movie.Id);
        model.Actors = _actorDal.GetNotInMovie(movie.Id)
            .Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.FullName })
            .ToList();
    }

    private List<SelectListItem> GetStudioList()
    {
        return _studioDal.GetAll()
            .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name })
            .ToList();
    }

    public IActionResult Details(int id)
    {
        var movie = _movieDal.GetById(id);
        if (movie == null)
        {
            return NotFound();
        }

        var studio = movie.StudioId.HasValue
            ? _studioDal.GetById(movie.StudioId.Value)
            : null;

        var viewModel = new MovieDetailsViewModel
        {
            Movie = movie,
            Studio = studio,
            Cast = _movieDal.GetCast(id),
            RuntimeFormatted = $"{movie.RuntimeMinutes / 60} h {movie.RuntimeMinutes % 60} min"
        };

        return View(viewModel);
    }
}