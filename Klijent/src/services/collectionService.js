import api from './api';

const mapStatusToSrpski = (status) => {
  if (status === 'Have') return 'Imam';
  if (status === 'Want') return 'Želim';
  if (status === 'Had') return 'Imao sam';
  return 'Ukloni';
};

const mapStatusToNumber = (status) => {
  if (status === 'Imam') return 1;
  if (status === 'Želim') return 2;
  if (status === 'Imao sam') return 3;
  return 0;
};

let cachedCollection = [];

export const getUserCollection = async () => {
  try {
    const res = await api.get('/Collection');
    const mapped = res.data.map(dto => ({
      perfumeId: dto.perfumeId,
      status: mapStatusToSrpski(dto.status),
      perfume: {
        id: dto.perfumeId,
        name: dto.name,
        brandName: dto.brandName,
        imageUrl: dto.imageUrl
      }
    }));
    cachedCollection = mapped;
    return mapped;
  } catch (error) {
    console.error("Greška pri dohvatanju kolekcije", error);
    return [];
  }
};

export const updatePerfumeStatus = async (perfumeId, status) => {
  try {
    if (status === 'Ukloni') {
      await api.delete(`/Collection/${perfumeId}`);
    } else {
      const statusCode = mapStatusToNumber(status);
      await api.post('/Collection', { perfumeId, status: statusCode });
    }

    const existingIndex = cachedCollection.findIndex(item => item.perfumeId === perfumeId);
    if (existingIndex !== -1) {
      if (status === 'Ukloni') {
        cachedCollection.splice(existingIndex, 1);
      } else {
        cachedCollection[existingIndex].status = status;
      }
    } else if (status !== 'Ukloni') {
      cachedCollection.push({ perfumeId, status });
    }

    return { success: true };
  } catch (error) {
    console.error("Greška pri ažuriranju statusa parfema", error);
    throw error;
  }
};

export const getPerfumeStatus = (perfumeId) => {
  const item = cachedCollection.find(item => item.perfumeId === perfumeId);
  return item ? item.status : 'Ukloni';
};
