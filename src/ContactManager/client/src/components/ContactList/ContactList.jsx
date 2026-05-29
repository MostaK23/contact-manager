import ContactCard from "../ContactCard/ContactCard";
import "./ContactList.css"

const ContactList = ({ contacts, onEditContact, onDeleteContact }) => {
  return (
    <div className="contact-list-container">
      {contacts.map(contact => (
        <ContactCard
          key={contact.id}
          contact={contact}
          onEdit={onEditContact}
          onDelete={onDeleteContact}
        />
      ))}
    </div>
  );
}

export default ContactList;