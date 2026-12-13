#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
apps_dir="$repo_root/mini-apps"
dist_dir="$apps_dir/dist"

mkdir -p "$dist_dir"
rm -f "$dist_dir"/*.zip

built=0
for app_dir in "$apps_dir"/*/; do
  app_name="$(basename "$app_dir")"
  [ "$app_name" = "dist" ] && continue
  [ -f "$app_dir/app.json" ] || continue
  read -r slug version < <(python3 -c "import json,sys;m=json.load(open(sys.argv[1]));print(m['slug'], m['version'])" "$app_dir/app.json")
  zip_name="$slug-v$version.zip"
  (cd "$app_dir" && zip -rq "$dist_dir/$zip_name" . -x '.DS_Store' '*/.DS_Store')
  echo "built $zip_name"
  built=$((built + 1))
done

echo "$built zip(s) in $dist_dir"
