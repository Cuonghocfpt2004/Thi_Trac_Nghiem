const { readFile, writeFile } = require("node:fs/promises");
const path = require("node:path");
const { PDFParse } = require("pdf-parse");

async function main() {
  const sourcePath = process.argv[2];
  const pageNumber = Number(process.argv[3]);
  const outputPath = process.argv[4];

  if (!sourcePath || !pageNumber || !outputPath) {
    throw new Error(
      "Usage: node tools/render-pdf-page.js <pdf-path> <page-number> <output-path>",
    );
  }

  const parser = new PDFParse({ data: await readFile(path.resolve(sourcePath)) });

  try {
    const image = await parser.getScreenshot({
      first: pageNumber,
      last: pageNumber,
      scale: 2,
    });

    await writeFile(path.resolve(outputPath), image.buffer);
    console.log(`Wrote image to ${path.resolve(outputPath)}`);
  } finally {
    await parser.destroy();
  }
}

main().catch((error) => {
  console.error(error);
  process.exit(1);
});
