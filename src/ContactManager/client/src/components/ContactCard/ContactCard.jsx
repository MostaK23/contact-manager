import "./ContactCard.css";

const ContactCard = ({ contact, onEdit, onDelete }) => {
  return (
    <div className="contact-card">
      <h3>{contact.name}</h3>
      <p><strong>Телефон:</strong> {contact.mobilePhone}</p>
      <p><strong>Работа:</strong> {contact.jobTitle || "-"}</p>
      <p><strong>Дата рождения:</strong> {contact.birthDate || "-"}</p>

      <div className="contact-card-actions">
        <button className="btn-edit" onClick={() => onEdit(contact.id)}>
          Редактировать
        </button>
        <button className="btn-delete" onClick={() => onDelete(contact.id)}>
          Удалить
        </button>
      </div>
    </div>
  );
};

export default ContactCard;