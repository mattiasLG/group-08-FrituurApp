const fs = require('node:fs/promises');
const path = require('node:path');

async function main() {
  const appRoot = process.cwd();
  const app = path.basename(appRoot);
  if (
    !['customer-app', 'admin-app', 'kitchen-app'].includes(app) ||
    appRoot !== path.resolve(__dirname, '..', app)
  ) {
    throw new Error('Run npm run sync:assets from one of the frontend apps.');
  }

  // Angular only accepts asset inputs within each app's workspace.
  // The committed shared folder is the source; this copy is generated locally.
  const source = path.join(__dirname, 'assets');
  const destination = path.join(appRoot, '.generated-assets');
  await fs.cp(source, destination, { recursive: true, force: true });
  console.log(`Shared Dorvé photos and fonts prepared for ${app}.`);
}

main().catch((error) => {
  console.error(error.message);
  process.exitCode = 1;
});
