import api from './api';

const mockReviews = [
  {
    id: 1,
    perfumeId: 1,
    username: "MarkoM",
    rating: 5,
    comment: "Jedan od najboljih parfema koje sam probao! Jako dugotrajan.",
    createdAt: new Date().toISOString(),
  },
  {
    id: 2,
    perfumeId: 1,
    username: "AnaParfums",
    rating: 4,
    comment: "Sviđa mi se otvaranje, ali baza na mojoj koži ispari posle 4 sata.",
    createdAt: new Date(Date.now() - 86400000).toISOString(),
  }
];

export const getReviewsForPerfume = async (perfumeId) => {
  try {
    const response = await api.get(`/Review/${perfumeId}`);
    return response.data;
  } catch (error) {
    console.error(`Greška pri dohvatanju recenzija za parfem ${perfumeId}:`, error);
    return [];
  }
};

export const addReview = async (reviewData) => {
  try {
    const response = await api.post('/Review', reviewData);
    return response.data;
  } catch (error) {
    console.error('Greška pri dodavanju recenzije:', error);
    throw error;
  }
};

export const reportReview = async (reviewId, reason = "Neprimeren sadržaj") => {
  try {
    const response = await api.post('/Moderation/report-review', {
      reviewId,
      reason
    });
    return response.data;
  } catch (error) {
    console.error(`Greška pri prijavljivanju recenzije ${reviewId}:`, error);
    throw error;
  }
};

export const deleteReview = async (reviewId) => {
  try {
    const response = await api.delete(`/Review/${reviewId}`);
    return response.data;
  } catch (error) {
    console.error(`Greška pri brisanju recenzije ${reviewId}:`, error);
    throw error;
  }
};
