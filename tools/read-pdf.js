const { readFile, writeFile } = require("node:fs/promises");
const path = require("node:path");
const { PDFParse } = require("pdf-parse");

async function main() {
  const sourcePath = process.argv[2];
  const outputPath = process.argv[3];

  if (!sourcePath) {
    throw new Error("Usage: node tools/read-pdf.js <pdf-path> [output-path]");
  }

  const absoluteSourcePath = path.resolve(sourcePath);
  const parser = new PDFParse({ data: await readFile(absoluteSourcePath) });

  try {
    const result = await parser.getText();

    if (outputPath) {
      await writeFile(path.resolve(outputPath), result.text, "utf8");
      console.log(`Wrote text to ${path.resolve(outputPath)}`);
      return;
    }

    console.log(result.text);
  } finally {
    await parser.destroy();
  }
}

main().catch((error) => {
  console.error(error);
  process.exit(1);
});
