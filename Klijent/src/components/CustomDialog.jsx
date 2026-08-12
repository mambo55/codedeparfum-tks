import React, { useState, useEffect } from 'react';
import { createPortal } from 'react-dom';
import styles from './CustomDialog.module.css';

const CustomDialog = ({ isOpen, title, message, isPrompt, hideCancel, defaultValue = '', inputPlaceholder = '', confirmText = 'Potvrdi', cancelText = 'Otkaži', onConfirm, onClose }) => {
  const [val, setVal] = useState(defaultValue);

  useEffect(() => {
    if (isOpen) {
      setVal(defaultValue);
    }
  }, [isOpen, defaultValue]);

  if (!isOpen) return null;

  return createPortal(
    <div className={styles.overlay} onClick={onClose}>
      <div className={styles.modal} onClick={(e) => e.stopPropagation()}>
        <h3 className={styles.title}>{title}</h3>
        {message && <p className={styles.message}>{message}</p>}
        {isPrompt && (
          <input
            type="text"
            className={styles.input}
            value={val}
            onChange={(e) => setVal(e.target.value)}
            placeholder={inputPlaceholder}
            autoFocus
            onKeyDown={(e) => {
              if (e.key === 'Enter') (onConfirm ? onConfirm(val) : onClose());
              if (e.key === 'Escape') onClose();
            }}
          />
        )}
        <div className={styles.actions}>
          <button className={styles.confirmBtn} onClick={() => (onConfirm ? onConfirm(isPrompt ? val : true) : onClose())}>
            {confirmText}
          </button>
          {!hideCancel && (
            <button className={styles.cancelBtn} onClick={onClose}>
              {cancelText}
            </button>
          )}
        </div>
      </div>
    </div>,
    document.body
  );
};

export default CustomDialog;
