import api from './api';

export const suggestPerfume = async (suggestionData) => {
  try {
    const response = await api.post('/Suggestion', suggestionData);
    return response.data;
  } catch (error) {
    console.error('Greška pri slanju predloga parfema:', error);
    throw error;
  }
};
