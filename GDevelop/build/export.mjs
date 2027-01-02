import { parseArgs } from "node:util";
import { resolve } from "node:path";
import { rm } from "node:fs/promises";
import { loadProject, exportProject } from "gdcore-tools";

const { values } = parseArgs({
  options: {
    project: { type: "string", default: "../game.json" },
    out: { type: "string", default: "../cordova" },
    target: { type: "string", default: "cordova" },
  },
});

const projectPath = resolve(values.project);
const outDir = resolve(values.out);
console.log("Loading GDevelop project:", projectPath);
const project = await loadProject(projectPath);
try {
  console.log("Exporting GDevelop project for:", values.target);
  await rm(outDir, { recursive: true, force: true });
  await exportProject(project, outDir, values.target);
  console.log("GDevelop export complete:", outDir);
} finally {
  project.delete();
}
