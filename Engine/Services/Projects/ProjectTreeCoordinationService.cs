using System;
using System.Linq;
using System.Threading.Tasks;
using ThreeDPrintProjectTracker.Engine.Interfaces;
using ThreeDPrintProjectTracker.Engine.Interfaces.Materials;
using ThreeDPrintProjectTracker.Engine.Interfaces.Printing;
using ThreeDPrintProjectTracker.Engine.Interfaces.Projects;
using ThreeDPrintProjectTracker.Engine.Models.Materials;
using ThreeDPrintProjectTracker.Engine.Models.Printing;
using ThreeDPrintProjectTracker.Engine.Models.Projects;

namespace ThreeDPrintProjectTracker.Engine.Services
{
    public class ProjectTreeCoordinationService : IProjectTreeCoordinationService
    {
        private readonly IFileManagementService _fileManagementService;
        private readonly IProjectTreeBuilderService _projectTreeBuilderService;

        private readonly IMaterialService _materialService;
        private readonly IPrinterProfileService _printerProfileService;
        private readonly ISpoolService _spoolService;

        public ProjectTreeCoordinationService(IFileManagementService fileManagementService, IProjectTreeBuilderService projectTreeBuilderService, IMaterialService materialService,
            IPrinterProfileService printerProfileService, ISpoolService spoolService)
        {
            _fileManagementService = fileManagementService ?? throw new ArgumentNullException(nameof(fileManagementService));

            _projectTreeBuilderService = projectTreeBuilderService ?? throw new ArgumentNullException(nameof(projectTreeBuilderService));

            _materialService = materialService ?? throw new ArgumentNullException(nameof(materialService));

            _printerProfileService = printerProfileService ?? throw new ArgumentNullException(nameof(printerProfileService));

            _spoolService = spoolService ?? throw new ArgumentNullException(nameof(spoolService));
        }

        public Task<ProjectLoadResult> CreateNewProjectAsync(string projectFolderPath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(projectFolderPath);

            _materialService.ResetToDefaults();
            _printerProfileService.ResetToDefaults();
            _spoolService.ResetToDefaults();

            var tree = _projectTreeBuilderService.BuildTree(projectFolderPath);

            return Task.FromResult(new ProjectLoadResult
            {
                ProjectTreeItems = tree,
                TreeViewState = new TreeViewState()
            });
        }

        public async Task<ProjectLoadResult> LoadProjectsAsync(string projectFolderPath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(projectFolderPath);

            var project = await _fileManagementService.LoadProjectAsync(projectFolderPath);

            if (project != null)
            {
                ValidateProject(project);

                _materialService.ReplaceMaterials(project.Materials);
                _printerProfileService.ReplaceProfiles(project.PrinterProfiles);
                _spoolService.ReplaceSpools(project.Spools);
            }
            else
            {
                _materialService.ResetToDefaults();
                _printerProfileService.ResetToDefaults();
                _spoolService.ResetToDefaults();
            }

            var tree = _projectTreeBuilderService.BuildTree(projectFolderPath);

            return new ProjectLoadResult
            {
                ProjectTreeItems = tree,
                TreeViewState = project?.TreeView ?? new TreeViewState()
            };
        }

        public async Task SaveProjectsAsync(string projectFolderPath, TreeViewState treeViewState)
        {
            ArgumentNullException.ThrowIfNull(treeViewState);

            var project = new ProjectSaveData
            {
                Version = 1,
                Materials = _materialService.GetAllMaterials().ToList(),
                PrinterProfiles = _printerProfileService
                    .GetAllPrinterProfiles().ToList(),
                Spools = _spoolService.GetAllSpools().ToList(),
                TreeView = treeViewState
            };

            await _fileManagementService.SaveProjectAsync(
                projectFolderPath,
                project);
        }

        private static void ValidateProject(ProjectSaveData project)
        {
            if (project.Version != 1)
            {
                throw new InvalidOperationException(
                    $"Unsupported project version: {project.Version}");
            }

            ArgumentNullException.ThrowIfNull(project.Materials);
            ArgumentNullException.ThrowIfNull(project.PrinterProfiles);
            ArgumentNullException.ThrowIfNull(project.Spools);

            var materialIds = project.Materials
                .Select(m => m.Id)
                .ToHashSet();

            var profileIds = project.PrinterProfiles
                .Select(p => p.Id)
                .ToHashSet();

            var spoolIds = project.Spools
                .Select(s => s.Id)
                .ToHashSet();

            if (materialIds.Count != project.Materials.Count)
                throw new InvalidOperationException("Duplicate material IDs found.");

            if (profileIds.Count != project.PrinterProfiles.Count)
                throw new InvalidOperationException("Duplicate printer profile IDs found.");

            if (spoolIds.Count != project.Spools.Count)
                throw new InvalidOperationException("Duplicate spool IDs found.");

            if (!materialIds.Contains(DefaultMaterialCatalog.Pla.Id))
                throw new InvalidOperationException("The project is missing its default PLA material.");

            if (!profileIds.Contains(DefaultPrinterProfiles.Default.Id))
                throw new InvalidOperationException("The project is missing its default printer profile.");

            if (!spoolIds.Contains(DefaultSpools.Default.Id))
                throw new InvalidOperationException("The project is missing its default spool.");

            foreach (var spool in project.Spools)
            {
                if (!materialIds.Contains(spool.MaterialId))
                {
                    throw new InvalidOperationException(
                        $"Spool '{spool.Name}' references a material that does not exist.");
                }
            }
        }
    }
}
