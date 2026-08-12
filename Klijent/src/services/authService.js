import api from './api';

export const login = async (email, password) => {
  try {
    const response = await api.post('/Auth/Login', { email, password });
    return response.data;
  } catch (error) {
    throw error.response?.data || "Došlo je do greške prilikom logovanja.";
  }
};

export const register = async (userData) => {
  try {
    const response = await api.post('/Auth/Register', userData);
    return response.data;
  } catch (error) {
    throw error.response?.data || "Došlo je do greške prilikom registracije.";
  }
};