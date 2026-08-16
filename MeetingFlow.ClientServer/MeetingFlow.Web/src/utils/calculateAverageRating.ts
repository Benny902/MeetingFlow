export function calculateAverageRating(ratings: number[]) {
  if (ratings.length === 0) return "N/A";

  return (ratings.reduce((sum, rating) => sum + rating, 0) / ratings.length).toFixed(1);
}
