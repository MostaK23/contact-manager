import { useEffect, useState } from "react";
import "./ContactForm.css";

const ContactForm = ({
  isOpen, onClose, onSubmit,
  initialContactData,
  error: { errorMessage, validationErrors }
}) => {
  const [formData, setFormData] = useState({
    name: "",
    mobilePhone: "",
    jobTitle: "",
    birthDate: "",
  });

  useEffect(() => {
    if (initialContactData) {
      setFormData(initialContactData);
    } else {
      setFormData({
        name: "",
        mobilePhone: "",
        jobTitle: "",
        birthDate: "",
      });
    }
  }, [initialContactData, isOpen]);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData(prevState => ({
      ...prevState,
      [name]: value,
    }));
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    if (formData.name && formData.mobilePhone) {
      onSubmit(formData);
    }
  };

  if (!isOpen) {
    return null;
  }

  return (
    <div className="contact-form-overlay">
      <div className="contact-form-container">
        <h2>{initialContactData ? "Редактировать Контакт" : "Добавить Новый Контакт"}</h2>
        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label htmlFor="name">Имя:</label>
            <input
              type="text"
              id="name"
              name="name"
              value={formData.name}
              onChange={handleChange}
              required
            />
            {validationErrors?.name && <div className="invalid-field-message">{validationErrors.name}</div>}
          </div>
          <div className="form-group">
            <label htmlFor="mobilePhone">Телефон:</label>
            <input
              type="text"
              id="mobilePhone"
              name="mobilePhone"
              value={formData.mobilePhone}
              onChange={handleChange}
              required
              placeholder="+123456789"
              pattern="^\+\d+$"
            />
            {validationErrors?.mobilePhone && <div className="invalid-field-message">{validationErrors.mobilePhone}</div>}
          </div>
          <div className="form-group">
            <label htmlFor="jobTitle">Работа:</label>
            <input
              type="text"
              id="jobTitle"
              name="jobTitle"
              value={formData.jobTitle}
              onChange={handleChange}
            />
            {validationErrors?.jobTitle && <div className="invalid-field-message">{validationErrors.jobTitle}</div>}
          </div>
          <div className="form-group">
            <label htmlFor="birthDate">Дата рождения:</label>
            <input
              type="date"
              id="birthDate"
              name="birthDate"
              max="9999-12-31"
              value={formData.birthDate}
              onChange={handleChange}
            />
            {validationErrors?.birthDate && <div className="invalid-field-message">{validationErrors.birthDate}</div>}
          </div>
          <div>
            {errorMessage && <div className="invalid-field-message">{errorMessage}</div>}
          </div>
          <div className="form-actions">
            <button type="submit" className="btn-save">
              {initialContactData ? "Сохранить" : "Добавить"}
            </button>
            <button type="button" className="btn-cancel" onClick={onClose}>
              Отмена
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default ContactForm;
