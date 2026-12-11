#!/bin/sh
set -eu
python -m venv .venv
. .venv/bin/activate
pip install -e .
echo installed dead-by-daylight-menu
# wfne-c0f6
