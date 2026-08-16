import { describe, expect, it } from "vitest";
import { calculateAverageRating } from "../calculateAverageRating";

describe("calculateAverageRating", () => {
  it.each([
    [[5, 4, 3], "4.0"],
    [[], "N/A"],
    [[1], "1.0"],
  ])("calculates %j as %s", (ratings, expected) => {
    expect(calculateAverageRating(ratings)).toBe(expected);
  });
});
