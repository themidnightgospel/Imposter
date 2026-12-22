# Running the Docs Locally

Follow these steps from the repository root.

## 1. (Optional) Create a Virtual Environment

```powershell
py -3 -m venv .venv
.\.venv\Scripts\Activate.ps1
```

On macOS/Linux:

```bash
python3 -m venv .venv
source .venv/bin/activate
```

## 2. Install Documentation Dependencies

```powershell
pip install -r docs/requirements.txt
```

This installs `mkdocs`, `mkdocs-material`, and `mike`.

## 3. Serve the Site

```powershell
python -m mkdocs serve -f docs/mkdocs.yml
```

MkDocs will build the site and watch for changes. Browse to the URL it prints
(typically http://127.0.0.1:8000/) to view the docs. Press `Ctrl+C` to stop the server.

## 4. Publish to GitHub Pages (CI)

The repository includes a GitHub Actions workflow that publishes the site to the `gh-pages` branch using `mike`:

- Workflow: `.github/workflows/docs.yml`
- Triggers: a published release (through `publish.yml`) or manual dispatch

Pushing to `master` does not publish the docs. The workflow will:

- Install MkDocs + Material + mike from `docs/requirements.txt`
- Deploy as the release version, or the version entered for a manual run (`dev` by default), and update the `latest` alias
- Push to the `gh-pages` branch on the repository

## 5. Publish Locally (optional)

You can publish a local build using `mike` if you have push access:

```powershell
python -m pip install --upgrade pip
pip install -r docs/requirements.txt

# From repo root
mike deploy -F docs/mkdocs.yml --push --remote origin --branch gh-pages --update-aliases dev latest
mike set-default -F docs/mkdocs.yml --push --remote origin --branch gh-pages latest
```

This updates the GitHub Pages site immediately with the `dev` version and sets `latest` as the default.
