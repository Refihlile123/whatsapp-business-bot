namespace WhatsappNet.Api.Util
{
    public class Util : IUtil
    {
        public object TextMessage(string message, string number)
        {
            
            return new
            {
                messaging_product = "whatsapp",
                to = number,
                type = "text",
                text = new
                {
                    body = message
                }
            };
        }

        public object ImageMessage(string url, string number)
        {

            return new
            {
                messaging_product = "whatsapp",
                to = number,
                type = "image",
                image = new
                {
                    link = url
                }
            };
        }


        public object AudioMessage(string url, string number)
        {

            return new
            {
                messaging_product = "whatsapp",
                to = number,
                type = "audio",
                audio = new
                {
                    link = url
                }
            };
        }

        public object LocationMessage( string number)
        {

            return new
            {
                messaging_product = "whatsapp",
                to = number,
                type = "location",
                location = new
                {
                    latitude = "-26.02012773377523",
                    longitude = "28.013008802491907",
                    name = "Montecasino",
                    address = "Montecasino Blvd, Fourways, Johannesburg, 2055"
                }
            };
        }
        public object VideoMessage(string url, string number)
        {

            return new
            {
                messaging_product = "whatsapp",
                to = number,
                type = "video",
                video = new
                {
                    link = url
                }
            };
        }
       public object DocumentMessage(string url, string number)
        {
            return new
            {
                messaging_product = "whatsapp",
                to = number,
                type = "document",
                document = new
                {
                    link = url
                }
            };
        }
        public object ButtonsMessage(string number)
        {

            return new
            {
                messaging_product = "whatsapp",
                to = number,
                type = "interactive",
                interactive = new
                {
                    type = "button",
                    body = new
                    {
                        text = "Select an option"
                    },

                    action = new
                    {
                        buttons = new List<object>
                        {
                            new 
                            {
                                type = "reply",
                                reply = new
                                {
                                    id = "0001",
                                    title = "Buy"
                                }

                            },

                            new
                            {
                                type = "reply",
                                reply = new
                                {
                                    id = "0002",
                                    title = "Sell"
                                }

                            }
                        }
                    }
                }
            };
        }
    }
}
