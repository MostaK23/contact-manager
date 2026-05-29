import { useEffect, useState } from "react";
import { StatusCodes } from "http-status-codes"
import ContactList from "../../components/ContactList";
import ContactForm from "../../components/ContactForm"
import "./ContactPage.css"
import { addContact, deleteContact, fetchContacts, updateContact } from "../../api/contactsApi";

const ContactPage = () => {
  const [contacts, setContacts] = useState([]);
  const [isFormOpen, setIsFormOpen] = useState(false);
  const [editingContact, setEditingContact] = useState(null);
  const [isLoading, setIsLoading] = useState(true);
  const [errors, setErrors] = useState({});

  useEffect(() => {
    const loadContacts = async () => {
      try {
        setIsLoading(true);
        const data = await fetchContacts();
        setContacts(data);
      } catch (error) {
        console.error(error);
        setErrors({
          loadingError: error.errorMessage,
        });
      } finally {
        setIsLoading(false);
      }
    };

    loadContacts();
  }, []);

  const handleEditContact = (contactId) => {
    const contactToEdit = contacts.find(contact => contact.id === contactId);
    setIsFormOpen(true);
    setEditingContact(contactToEdit);
  };

  const handleDeleteContact = async (contactId) => {
    try {
      const confirmDelete = confirm("Удалить контакт");
      if (!confirmDelete) {
        return;
      }

      await deleteContact(contactId);
      setContacts(contacts.filter(contact => contact.id !== contactId));
    } catch (error) {
      setErrors({
        ...error,
        errorMessage: error.errorMessage
      });
    }
  };

  const handleAddContact = () => {
    setEditingContact(null);
    setIsFormOpen(true);
    setErrors({});
  };

  const handleCloseForm = () => {
    setIsFormOpen(false);
    setEditingContact(null);
    setErrors({});
  }

  const handleSubmitContact = async (contactData) => {
    try {
      if (editingContact) {
        const data = await updateContact(contactData);
        setContacts(contacts.map(contact =>
          contact.id === editingContact.id ? contactData : contact
        ));
      } else {
        const generatedId = await addContact(contactData);
        contactData.id = generatedId;
        setContacts([...contacts, contactData]);
      }

      handleCloseForm();
      setErrors({});
    } catch (error) {
      setErrors({
        ...error,
        validationErrors: error.validationErrors,
      });
    }
  };

  if (isLoading) {
    return (
      <div className="ContactPage">
        <h1>Мои Контакты</h1>
        <p>Загрузка контактов...</p>
      </div>
    );
  }

  if (errors.loadingError) {
    return (
      <div className="ContactPage">
        <h1>Мои Контакты</h1>
        <p>{errors.loadingError}</p>
      </div>
    );
  }

  return (
    <div className="ContactPage">
      <h1>Мои Контакты</h1>
      <button className="btn-add-contact" onClick={handleAddContact}>
        Добавить Контакт
      </button>
      <ContactList
        contacts={contacts}
        onEditContact={handleEditContact}
        onDeleteContact={handleDeleteContact}
      />

      <ContactForm
        isOpen={isFormOpen}
        onClose={handleCloseForm}
        onSubmit={handleSubmitContact}
        initialContactData={editingContact}
        error={errors}
      />
    </div>
  );
}

export default ContactPage;
