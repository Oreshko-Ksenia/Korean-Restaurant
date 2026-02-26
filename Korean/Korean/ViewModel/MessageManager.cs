using Korean.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Korean.ViewModel
{
    public class MessageManager
    {
        private ObservableCollection<messagess> messages;

        public ObservableCollection<messagess> Messages
        {
            get
            {
                if (messages == null)
                {
                    messages = new ObservableCollection<messagess>(GetMessages());
                }
                return messages;
            }
        }

        public void AddMessage(string text)
        {
            using (var context = new Korean_Entities())
            {
                var message = new messagess
                {
                    Text = text,
                    Timestamp = DateTime.Now
                };

                context.messagess.Add(message);
                context.SaveChanges();

                if (messages == null)
                {
                    messages = new ObservableCollection<messagess>(GetMessages());
                }
                else
                {
                    messages.Add(message);
                }
            }
        }

        public List<messagess> GetMessages()
        {
            using (var context = new Korean_Entities())
            {
                return context.messagess.ToList();
            }
        }
    }
}
