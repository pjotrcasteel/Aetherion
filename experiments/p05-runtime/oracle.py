"""Independent reference for the four fixed integer-state fixtures (test only)."""
CASES = [(1, 1, 1, "f22889b5"), (12345, 256, 120, "c21eae02"),
         (12345, 4096, 240, "736e1ef5"), (98765, 256, 120, "e5d23c02")]
MASK = 0xffffffff

def reference(seed, count, ticks):
    state = seed

    def draw():
        nonlocal state
        state = (state ^ (state << 13)) & MASK
        state = (state ^ (state >> 17)) & MASK
        state = (state ^ (state << 5)) & MASK
        return state

    positions = [[draw() % 1024, draw() % 1024] for _ in range(count)]
    for _ in range(ticks):
        for point in positions:
            point[0] = (point[0] + draw() % 3 - 1) % 1024
            point[1] = (point[1] + draw() % 3 - 1) % 1024
    digest = 2166136261
    for value in [v for point in positions for v in point] + [seed, count, ticks, state]:
        digest = ((digest ^ value) * 16777619) & MASK
    return f"{digest:08x}"

if __name__ == "__main__":
    for seed, count, ticks, expected in CASES:
        actual = reference(seed, count, ticks)
        assert actual == expected, (seed, count, ticks, actual, expected)
        print(seed, count, ticks, actual)
