import api from './api';

export const getPendingSuggestions = async () => {
  try {
    const response = await api.get('/Suggestion/pending');
    return response.data;
  } catch (error) {
    throw error.response?.data || "Greška pri dohvatanju predloga.";
  }
};

export const approveSuggestion = async (id, description) => {
  try {
    const response = await api.post(`/Suggestion/${id}/approve`, { description });
    return response.data;
  } catch (error) {
    throw error.response?.data || "Greška pri odobravanju predloga.";
  }
};

export const rejectSuggestion = async (id) => {
  try {
    const response = await api.post(`/Suggestion/${id}/reject`);
    return response.data;
  } catch (error) {
    throw error.response?.data || "Greška pri odbijanju predloga.";
  }
};

export const getPendingReports = async () => {
  try {
    const response = await api.get('/Moderation/reports');
    return response.data;
  } catch (error) {
    throw error.response?.data || "Greška pri dohvatanju prijava.";
  }
};

export const resolveReport = async (reportId, action, customReason = null) => {
  try {
    const response = await api.post('/Moderation/reports/resolve', {
      reportId,
      action,
      customReason
    });
    return response.data;
  } catch (error) {
    throw error.response?.data || "Greška pri rešavanju prijave.";
  }
};
