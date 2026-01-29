import { operations } from './dist/LegacyOfficeConverter.js';
import { readFile, writeFile } from 'node:fs/promises';

async function run() {
    // Check if the exported object exists
    if (!operations) {
        console.error("Could not find 'operations' export. Check the names in your WIT file.");
        return;
    }

    const fileName = "test.doc";
    const fileBytes = await readFile(fileName);

    const convertResult = operations.convert(fileName, fileBytes);

    console.log(`${convertResult.fileName}`); // Should print converted file name
    console.log(`Output size: ${convertResult.bytes.length} bytes`); // Should print size of converted data
    console.log(`Content type: ${convertResult.contentType}`); // Should print content type

    await writeFile(convertResult.fileName, convertResult.bytes);
}

run().catch(console.error);