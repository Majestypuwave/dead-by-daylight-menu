"""Named sample presets. Values are examples for the write-up."""

PRESETS = {
    'Perk List': 'Dead by Daylight entry called Perk List.',
    'ESP': 'Preset ESP on the Dead by Daylight page.',
    'Generator Radar': 'Generator Radar for Dead by Daylight.',
}


def names():
    return list(PRESETS)


def get(name):
    return PRESETS[name]
# 9wue-694f
