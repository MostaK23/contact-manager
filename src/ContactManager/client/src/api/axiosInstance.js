import axios from "axios";
import { StatusCodes } from "http-status-codes"

const api = axios.create({
  baseURL: import.meta.env.BACKEND_URL || "https://localhost:7224/api",
  timeout: 10000,
  headers: {
    "Content-Type": "application/json",
  },
});

api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response) {
      const status = error.response.status;
      if (status === StatusCodes.BAD_REQUEST && error.response.data?.details) {
        const validationErrors = {};
        for (const [property, messages] of Object.entries(error.response.data.details)) {
          validationErrors[property] = messages.join(", ");
        }

        error.validationErrors = validationErrors;
      }

      if (error.response?.data?.message) {
        error.errorMessage = error.response.data.message;
      }
    }

    return Promise.reject(error);
  }
);

export default api;
