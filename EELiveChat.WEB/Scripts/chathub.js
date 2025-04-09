$(function() {
    var chat = $.connection.chatHub;

    chat.client.updateMessages = function(userId) {
        getMessages(userId);
    };

    // HUB indítása
    $.connection.hub.start().done(function() {
        var userId = $(".msg_history")[0].id.split("messageList")[1];

        if (userId) {
            getMessages(userId.replace(new RegExp("_", "g"), "-"));
        } else {
            getMessages(null);
        }

        $("#sendMessage").on("click", sendMessage);

        $("#message").on("keyup",
            function(e) {
                var key = e.which || e.keyCode || 0;
                if (key === 13) {
                    sendMessage();
                }
            });
    });

    // üzenet küldése
    function sendMessage() {
        var $message = $("#message");

        var message = $message.val();

        if (message) {
            var $recentList = $("#recentList");

            if ($recentList.length) {
                var customerIdVal = $recentList.find(".chat_list.active_chat [name='customerId']").val();

                chat.server.sendMessage(message, true, customerIdVal);

                var $messageList = $("#messageList");
                $messageList.empty();
            } else {
                chat.server.sendMessage(message, false, null);
            }

            $message.val("");
        }
    }

    // üzenetek lekérése
    function getMessages(userId) {
        var $recentList = $("#recentList");

        if ($recentList.length) {
            getUnSeenMessagesAjax($recentList);
        } else {
            getMessagesAjax(null, userId);
        }
    }

    // nem látott üzenetek lekérése AJAX
    function getUnSeenMessagesAjax($element) {
        $.ajax({
                url: getUrl("Chat", "GetUnSeenMessages"),
                type: "GET",
                cache: false
            })
            .done(function(result) {
                $element.empty().append(result);

                $("#recentList .chat_list").on("click",
                    function() {
                        $("#recentList .chat_list").not(this).removeClass("active_chat");
                        $(this).addClass("active_chat");

                        var customerIdVal = $(this).find("[name='customerId']").val();

                        getMessagesAjax(customerIdVal, null);
                    });
            });
    }

    // üzenetek lekérése AJAX
    function getMessagesAjax(customerId, userId) {
        var $messageList = $("#messageList");

        if (userId) {
            var selector = "#messageList" + userId.replace(new RegExp("-", "g"), "_");
            $messageList = $(selector);
        }

        if ($messageList.length) {
            $.ajax({
                    url: getUrl("Chat",
                        "GetMessages",
                        {
                            customerIdentifier: customerId
                        }),
                    type: "GET",
                    cache: false
                })
                .done(function(result) {
                    $messageList.empty().append(result);

                    $messageList.scrollTop($messageList[0].scrollHeight);
                });
        }
    }

    // url összeállítása
    function getUrl(controller, action, data) {
        var args = null;

        if (data) {
            var arr = [];

            for (var key in data) {
                if (!data.hasOwnProperty(key)) {
                    continue;
                }

                var encodedKey = encodeURIComponent(key);

                var el = data[key];

                if (el || el === 0) {
                    encodedKey = encodedKey + "=";

                    encodedKey = encodedKey + encodeURIComponent(el.toString());
                }

                arr.push(encodedKey);
            }
            args = arr.join("&");
        }

        var methodUrl = "/" + controller + "/" + action;

        var currentUrl = window.location;
        var baseUrl = currentUrl.protocol + "//" + currentUrl.host;

        return baseUrl + methodUrl + (args ? "?" + args : "");
    }
});
