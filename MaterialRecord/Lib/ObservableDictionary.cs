using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterialRecord.Lib
{
    #region observable dictionary
    public class ObservableDictionary<TKey, TValue> : IDictionary<TKey, TValue>,
                                                      ICollection<KeyValuePair<TKey, TValue>>,
                                                      INotifyPropertyChanged,
                                                      INotifyCollectionChanged
    {

        public event PropertyChangedEventHandler PropertyChanged;
        public event NotifyCollectionChangedEventHandler CollectionChanged;

        private Dictionary<TKey, TValue> _dictionary;

        public ObservableDictionary()
        {
            _dictionary = new Dictionary<TKey, TValue>();
        }

        public ObservableDictionary(IDictionary<TKey, TValue> dictionary)
        {
            _dictionary = new Dictionary<TKey, TValue>(dictionary);
        }

        private void RaisePropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void RaisePropertyChanged()
        {
            RaisePropertyChanged(nameof(Count));
            RaisePropertyChanged(nameof(Keys));
            RaisePropertyChanged(nameof(Values));
        }

        private void AddWithNotify(TKey key, TValue value)
        {
            //The same key cannot be reused
            if (_dictionary.ContainsKey(key))
                return;
            _dictionary.Add(key, value);
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, new KeyValuePair<TKey, TValue>(key, value)));
            RaisePropertyChanged();
        }

        private bool RemoveWithNotify(TKey key)
        {
            if (_dictionary.TryGetValue(key, out TValue value) && _dictionary.Remove(key))
            {
                // CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, new KeyValuePair<TKey, TValue>(key, value)));
                // NotifyCollectionChangedAction.Remove -> unable to execute normally
                CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
                RaisePropertyChanged();
                return true;
            }
            return false;
        }

        private void UpdateWithNotify(TKey key, TValue value)
        {
            if (_dictionary.TryGetValue(key, out TValue oldValue))
            {
                _dictionary[key] = value;
                // CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace,
                //                                                                      new KeyValuePair<TKey, TValue>(key, value),
                //                                                                      new KeyValuePair<TKey, TValue>(key, oldValue)));
                // NotifyCollectionChangedAction.Replace -> unable to execute normally
                CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
                RaisePropertyChanged();
            }
            else
            {
                AddWithNotify(key, value);
            }
        }

        #region IDictionary<TKey,TValue> interface
        public bool ContainsKey(TKey key)
        {
            return _dictionary.ContainsKey(key);
        }

        public void Add(TKey key, TValue value)
        {
            AddWithNotify(key, value);
        }

        public bool Remove(TKey key)
        {
            return RemoveWithNotify(key);
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            return _dictionary.TryGetValue(key, out value);
        }

        public TValue this[TKey key]
        {
            get { return _dictionary[key]; }
            set { UpdateWithNotify(key, value); }
        }

        public ICollection<TKey> Keys
        {
            get { return _dictionary.Keys; }
        }

        public ICollection<TValue> Values
        {
            get { return _dictionary.Values; }
        }
        #endregion

        #region ICollection interface   
        public void Add(KeyValuePair<TKey, TValue> item)
        {
            AddWithNotify(item.Key, item.Value);
        }

        public void Clear()
        {
            ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).Clear();
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
            RaisePropertyChanged();
        }

        public bool Contains(KeyValuePair<TKey, TValue> item)
        {
            return ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).Contains(item);
        }

        public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
            ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).CopyTo(array, arrayIndex);
        }

        public bool Remove(KeyValuePair<TKey, TValue> item)
        {
            return RemoveWithNotify(item.Key);
        }

        public int Count
        {
            get { return ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).Count; }
        }

        public bool IsReadOnly
        {
            get { return ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).IsReadOnly; }
        }
        #endregion

        #region IEnumerable interface
        IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
        {
            return ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IDictionary)_dictionary).GetEnumerator();
        }
        #endregion

    }
    #endregion
}
