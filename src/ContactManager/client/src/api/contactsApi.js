import api from "./axiosInstance";

const ENDPOINT = "/contacts";

export const fetchContacts = async () => {
  try {
    const response = await api.get(ENDPOINT);
    return response.data;
  } catch (error) {
    console.error("Ошибка при загрузке контактов");
    error.errorMessage ||= "Не удалось загрузить контакты";
    throw error;
  }
};

export const addContact = async (contactData) => {
  try {
    const response = await api.post(ENDPOINT, contactData);
    return response.data;
  } catch (error) {
    console.error("Ошибка при добавлении контакта");
    error.errorMessage ||= "Не удалось добавить контакт";
    throw error;
  }
};

export const updateContact = async (contactData) => {
  try {
    const response = await api.put(ENDPOINT, contactData);
    return response.data;
  } catch (error) {
    console.error("Ошибка при редактировании контакта");
    error.errorMessage ||= "Не удалось редактировать контакт";
    throw error;
  }
};

export const deleteContact = async (contactId) => {
  try {
    await api.delete(`${ENDPOINT}/${contactId}`);
    return true;
  } catch (error) {
    console.error("Ошибка при удалении контакта");
    error.errorMessage ||= "Не удалось удалить контакт";
    throw error;
  }
};
